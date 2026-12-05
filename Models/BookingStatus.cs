using System.Text.Json.Serialization;

namespace EventApi.Models;

/// <summary>
/// Статус бронирования.
/// </summary>
/// <remarks>
/// Сериализуется в JSON строкой (например, <c>"Pending"</c>), а не числом,
/// чтобы значения были наглядны в API и Swagger.
/// </remarks>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BookingStatus
{
    /// <summary>
    /// Бронь создана и ожидает обработки.
    /// </summary>
    Pending,

    /// <summary>
    /// Бронь подтверждена.
    /// </summary>
    Confirmed,

    /// <summary>
    /// Бронь отклонена.
    /// </summary>
    Rejected
}
