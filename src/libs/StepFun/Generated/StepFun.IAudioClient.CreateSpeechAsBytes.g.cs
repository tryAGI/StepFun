#nullable enable

namespace StepFun
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Generate speech from text
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StepFun.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> CreateSpeechAsBytesAsync(

            global::StepFun.SpeechRequest request,
            global::StepFun.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech from text
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StepFun.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateSpeechAsBytesAsStreamAsync(

            global::StepFun.SpeechRequest request,
            global::StepFun.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech from text
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StepFun.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StepFun.AutoSDKHttpResponse<global::System.IO.Stream>> CreateSpeechAsBytesAsStreamAsResponseAsync(

            global::StepFun.SpeechRequest request,
            global::StepFun.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech from text
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::StepFun.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> CreateSpeechAsBytesWriteToAsync(

            global::StepFun.SpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::StepFun.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech from text
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::StepFun.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::StepFun.AutoSDKHttpResponse<byte[]>> CreateSpeechAsBytesAsResponseAsync(

            global::StepFun.SpeechRequest request,
            global::StepFun.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate speech from text
        /// </summary>
        /// <param name="model">
        /// Supports step-tts-2, step-tts-mini, and stepaudio-2.5-tts.
        /// </param>
        /// <param name="input"></param>
        /// <param name="voice"></param>
        /// <param name="responseFormat"></param>
        /// <param name="speed"></param>
        /// <param name="volume"></param>
        /// <param name="instruction"></param>
        /// <param name="sampleRate"></param>
        /// <param name="streamFormat"></param>
        /// <param name="markdownFilter"></param>
        /// <param name="returnUrl"></param>
        /// <param name="voiceLabel"></param>
        /// <param name="pronunciationMap"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> CreateSpeechAsBytesAsync(
            string model,
            string input,
            string voice,
            global::StepFun.SpeechRequestResponseFormat? responseFormat = default,
            float? speed = default,
            float? volume = default,
            string? instruction = default,
            int? sampleRate = default,
            global::StepFun.SpeechRequestStreamFormat? streamFormat = default,
            bool? markdownFilter = default,
            bool? returnUrl = default,
            object? voiceLabel = default,
            global::System.Collections.Generic.IList<object>? pronunciationMap = default,
            global::StepFun.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}