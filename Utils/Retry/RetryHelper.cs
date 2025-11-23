using System;
using System.Threading;
using System.Threading.Tasks;
using RunoutInspection.Core.Interfaces;

namespace RunoutInspection.Utils.Retry
{
    /// <summary>
    /// 重试帮助类
    /// 提供异步操作的重试机制
    /// </summary>
    public static class RetryHelper
    {
        #region 带返回值的重试方法

        /// <summary>
        /// 执行异步操作并在失败时重试（带返回值） 
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="retryCount">重试次数（0表示只执行1次不重试）</param>
        /// <param name="delayMs">重试间隔（毫秒）</param>
        /// <param name="shouldRetry">判断是否应该重试的委托（可选）</param>
        /// <param name="logger">日志记录器（可选）</param>
        /// <param name="cancellationToken">取消令牌（可选）</param>
        /// <returns>操作结果</returns>
        /// <exception cref="ArgumentNullException">action为null时抛出</exception>
        /// <exception cref="ArgumentOutOfRangeException">retryCount或delayMs小于0时抛出</exception>
        /// <remarks>
        /// 使用示例：
        /// <code>
        /// var result = await RetryHelper.ExecuteWithRetryAsync(
        ///     action: async () => await ReadSensorValueAsync(),
        ///     retryCount: 3,
        ///     delayMs: 500,
        ///     shouldRetry: ex => ex is TimeoutException,
        ///     logger: logger
        /// );
        /// </code>
        /// </remarks>
        public static async Task<T> ExecuteWithRetryAsync<T>(
            Func<Task<T>> action,
            int retryCount = 3,
            int delayMs = 500,
            Func<Exception, bool> shouldRetry = null,
            ILogger logger = null,
            CancellationToken cancellationToken = default)
        {
            // 参数验证
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "action不能为null");
            }

            if (retryCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(retryCount), "重试次数不能小于0");
            }

            if (delayMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(delayMs), "延迟时间不能小于0");
            }

            // 默认的重试判断：所有异常都重试
            if (shouldRetry == null)
            {
                shouldRetry = ex => true;
            }

            Exception lastException = null;
            int attemptCount = 0;
            int maxAttempts = retryCount + 1; // 总尝试次数 = 首次执行 + 重试次数

            // 尝试执行
            for (attemptCount = 1; attemptCount <= maxAttempts; attemptCount++)
            {
                try
                {
                    // 检查取消令牌
                    cancellationToken.ThrowIfCancellationRequested();

                    // 记录尝试日志
                    if (attemptCount == 1)
                    {
                        logger?.Debug($"[RetryHelper] 第 {attemptCount} 次尝试执行操作");
                    }
                    else
                    {
                        logger?.Warning($"[RetryHelper] 第 {attemptCount} 次重试执行操作（剩余重试次数: {maxAttempts - attemptCount}）");
                    }

                    // 执行操作
                    T result = await action();

                    // 成功，记录日志并返回结果
                    if (attemptCount > 1)
                    {
                        logger?.Info($"[RetryHelper] 操作在第 {attemptCount} 次尝试后成功");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    // 记录异常日志
                    logger?.Warning($"[RetryHelper] 第 {attemptCount} 次尝试失败: {ex.GetType().Name} - {ex.Message}");

                    // 判断是否应该重试
                    bool canRetry = attemptCount < maxAttempts && shouldRetry(ex);

                    if (!canRetry)
                    {
                        // 不能重试，记录最终失败日志
                        if (attemptCount < maxAttempts)
                        {
                            logger?.Error($"[RetryHelper] 操作失败且不符合重试条件，放弃重试", ex);
                        }
                        else
                        {
                            logger?.Error($"[RetryHelper] 操作在 {attemptCount} 次尝试后最终失败", ex);
                        }

                        throw; // 重新抛出异常
                    }

                    // 延迟后重试
                    if (delayMs > 0)
                    {
                        logger?.Debug($"[RetryHelper] 等待 {delayMs}ms 后重试...");
                        await Task.Delay(delayMs, cancellationToken);
                    }
                }
            }

            // 理论上不会到达这里，但为了代码完整性
            throw new InvalidOperationException("重试逻辑异常", lastException);
        }

        #endregion

        #region 无返回值的重试方法

        /// <summary>
        /// 执行异步操作并在失败时重试（无返回值）
        /// </summary>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="retryCount">重试次数（0表示只执行1次不重试）</param>
        /// <param name="delayMs">重试间隔（毫秒）</param>
        /// <param name="shouldRetry">判断是否应该重试的委托（可选）</param>
        /// <param name="logger">日志记录器（可选）</param>
        /// <param name="cancellationToken">取消令牌（可选）</param>
        /// <exception cref="ArgumentNullException">action为null时抛出</exception>
        /// <exception cref="ArgumentOutOfRangeException">retryCount或delayMs小于0时抛出</exception>
        /// <remarks>
        /// 使用示例：
        /// <code>
        /// await RetryHelper.ExecuteWithRetryAsync(
        ///     action: async () => await ConnectToDeviceAsync(),
        ///     retryCount: 3,
        ///     delayMs: 1000,
        ///     shouldRetry: ex => ex is SocketException,
        ///     logger: logger
        /// );
        /// </code>
        /// </remarks>
        public static async Task ExecuteWithRetryAsync(
            Func<Task> action,
            int retryCount = 3,
            int delayMs = 500,
            Func<Exception, bool> shouldRetry = null,
            ILogger logger = null,
            CancellationToken cancellationToken = default)
        {
            // 参数验证
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "action不能为null");
            }

            if (retryCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(retryCount), "重试次数不能小于0");
            }

            if (delayMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(delayMs), "延迟时间不能小于0");
            }

            // 默认的重试判断：所有异常都重试
            if (shouldRetry == null)
            {
                shouldRetry = ex => true;
            }

            Exception lastException = null;
            int attemptCount = 0;
            int maxAttempts = retryCount + 1; // 总尝试次数 = 首次执行 + 重试次数

            // 尝试执行
            for (attemptCount = 1; attemptCount <= maxAttempts; attemptCount++)
            {
                try
                {
                    // 检查取消令牌
                    cancellationToken.ThrowIfCancellationRequested();

                    // 记录尝试日志
                    if (attemptCount == 1)
                    {
                        logger?.Debug($"[RetryHelper] 第 {attemptCount} 次尝试执行操作");
                    }
                    else
                    {
                        logger?.Warning($"[RetryHelper] 第 {attemptCount} 次重试执行操作（剩余重试次数: {maxAttempts - attemptCount}）");
                    }

                    // 执行操作
                    await action();

                    // 成功，记录日志并返回
                    if (attemptCount > 1)
                    {
                        logger?.Info($"[RetryHelper] 操作在第 {attemptCount} 次尝试后成功");
                    }

                    return;
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    // 记录异常日志
                    logger?.Warning($"[RetryHelper] 第 {attemptCount} 次尝试失败: {ex.GetType().Name} - {ex.Message}");

                    // 判断是否应该重试
                    bool canRetry = attemptCount < maxAttempts && shouldRetry(ex);

                    if (!canRetry)
                    {
                        // 不能重试，记录最终失败日志
                        if (attemptCount < maxAttempts)
                        {
                            logger?.Error($"[RetryHelper] 操作失败且不符合重试条件，放弃重试", ex);
                        }
                        else
                        {
                            logger?.Error($"[RetryHelper] 操作在 {attemptCount} 次尝试后最终失败", ex);
                        }

                        throw; // 重新抛出异常
                    }

                    // 延迟后重试
                    if (delayMs > 0)
                    {
                        logger?.Debug($"[RetryHelper] 等待 {delayMs}ms 后重试...");
                        await Task.Delay(delayMs, cancellationToken);
                    }
                }
            }

            // 理论上不会到达这里，但为了代码完整性
            throw new InvalidOperationException("重试逻辑异常", lastException);
        }

        #endregion

        #region 指数退避重试方法（高级）

        /// <summary>
        /// 执行异步操作并使用指数退避策略重试（带返回值）
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="initialDelayMs">初始延迟（毫秒）</param>
        /// <param name="maxDelayMs">最大延迟（毫秒）</param>
        /// <param name="shouldRetry">判断是否应该重试的委托（可选）</param>
        /// <param name="logger">日志记录器（可选）</param>
        /// <param name="cancellationToken">取消令牌（可选）</param>
        /// <returns>操作结果</returns>
        /// <remarks>
        /// 指数退避策略：每次重试的延迟时间翻倍
        /// 例如：initialDelayMs=500 → 第1次重试延迟500ms, 第2次1000ms, 第3次2000ms
        /// 使用场景：网络抖动、服务器负载高等需要逐渐降低重试频率的场景
        /// </remarks>
        public static async Task<T> ExecuteWithExponentialBackoffAsync<T>(
            Func<Task<T>> action,
            int retryCount = 3,
            int initialDelayMs = 500,
            int maxDelayMs = 30000,
            Func<Exception, bool> shouldRetry = null,
            ILogger logger = null,
            CancellationToken cancellationToken = default)
        {
            // 参数验证
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action), "action不能为null");
            }

            if (retryCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(retryCount), "重试次数不能小于0");
            }

            if (initialDelayMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialDelayMs), "初始延迟不能小于0");
            }

            if (maxDelayMs < initialDelayMs)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDelayMs), "最大延迟不能小于初始延迟");
            }

            // 默认的重试判断：所有异常都重试
            if (shouldRetry == null)
            {
                shouldRetry = ex => true;
            }

            Exception lastException = null;
            int currentDelayMs = initialDelayMs;
            int attemptCount = 0;
            int maxAttempts = retryCount + 1;

            // 尝试执行
            for (attemptCount = 1; attemptCount <= maxAttempts; attemptCount++)
            {
                try
                {
                    // 检查取消令牌
                    cancellationToken.ThrowIfCancellationRequested();

                    // 记录尝试日志
                    if (attemptCount == 1)
                    {
                        logger?.Debug($"[RetryHelper-ExponentialBackoff] 第 {attemptCount} 次尝试执行操作");
                    }
                    else
                    {
                        logger?.Warning($"[RetryHelper-ExponentialBackoff] 第 {attemptCount} 次重试执行操作（剩余重试次数: {maxAttempts - attemptCount}）");
                    }

                    // 执行操作
                    T result = await action();

                    // 成功，记录日志并返回结果
                    if (attemptCount > 1)
                    {
                        logger?.Info($"[RetryHelper-ExponentialBackoff] 操作在第 {attemptCount} 次尝试后成功");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    // 记录异常日志
                    logger?.Warning($"[RetryHelper-ExponentialBackoff] 第 {attemptCount} 次尝试失败: {ex.GetType().Name} - {ex.Message}");

                    // 判断是否应该重试
                    bool canRetry = attemptCount < maxAttempts && shouldRetry(ex);

                    if (!canRetry)
                    {
                        // 不能重试，记录最终失败日志
                        if (attemptCount < maxAttempts)
                        {
                            logger?.Error($"[RetryHelper-ExponentialBackoff] 操作失败且不符合重试条件，放弃重试", ex);
                        }
                        else
                        {
                            logger?.Error($"[RetryHelper-ExponentialBackoff] 操作在 {attemptCount} 次尝试后最终失败", ex);
                        }

                        throw; // 重新抛出异常
                    }

                    // 指数退避延迟
                    if (currentDelayMs > 0)
                    {
                        logger?.Debug($"[RetryHelper-ExponentialBackoff] 等待 {currentDelayMs}ms 后重试...");
                        await Task.Delay(currentDelayMs, cancellationToken);

                        // 下次延迟时间翻倍，但不超过最大延迟
                        currentDelayMs = Math.Min(currentDelayMs * 2, maxDelayMs);
                    }
                }
            }

            // 理论上不会到达这里，但为了代码完整性
            throw new InvalidOperationException("重试逻辑异常", lastException);
        }

        #endregion
    }
}
