namespace Tsumiki.View;

internal static class AudioParameterExtensions
{
    extension(AudioParameter parameter)
    {
        /// <summary>
        /// 正規化された値 [0, 1]。設定した値は <see cref="AudioParameter.PlainValue"/> を通じてホストに通知されます。
        /// </summary>
        public double NormalizedValue
        {
            get => ((IAudioParameter)parameter).NormalizedValue;
            set => parameter.PlainValue = parameter.NormalizedToPlain(value);
        }

        /// <summary>
        /// 正規化された既定値 [0, 1]。
        /// </summary>
        public double DefaultNormalizedValue => parameter.ParameterInfo.DefaultNormalizedValue;

        /// <summary>
        /// 離散的な値のステップ数。連続的なパラメータの場合は 0。
        /// </summary>
        public int StepCount => parameter.ParameterInfo.StepCount;
    }
}
