# StatImageGen

![.NET](https://img.shields.io/badge/.NET-8-blueviolet)
![Build Status](https://img.shields.io/badge/build-passing-brightgreen)
![License](https://img.shields.io/badge/license-MIT-green)

A modern, high-performance user statistics card generator built with **.NET 8** and **ASP.NET Core 8**. This service generates beautiful, customizable profile statistics images from HTML templates and serves them via direct URLs, perfect for embedding in Discord bots, websites, forums, or any application that needs dynamic user profile cards.

## ✨ Key Features

-   **Dynamic Statistics Cards**: Generate personalized profile cards with user stats (XP, level, avatar, role).
-   **HTML Template System**: Fully customizable templates stored in the `Template` folder for easy design modifications.
-   **Headless Browser Rendering**: Uses PuppeteerSharp to convert HTML to high-quality PNG images.
-   **External Image Hosting**: Automatically uploads generated images to ImgBB for reliable CDN delivery.
-   **Direct URL Response**: Returns a ready-to-use image URL that can be embedded anywhere.
-   **RESTful API**: Simple HTTP endpoint for seamless integration with any application.

## 🛠️ Technology Stack

-   **[.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)**: The core platform, utilizing modern performance improvements and language features.
-   **[ASP.NET Core 8](https://learn.microsoft.com/aspnet/core/)**: For building the web API with Minimal APIs or Controllers.
-   **[PuppeteerSharp](https://www.puppeteersharp.com/)**: A .NET port of Puppeteer for controlling headless Chrome/Chromium to render HTML as images.
-   **[ImgBB API](https://api.imgbb.com/)**: For hosting generated images on a reliable CDN.
-   **API Key Authentication**: Secure endpoints using API key-based authentication.
-   **HTML/CSS**: For creating beautiful, responsive card templates.

## 🚀 Getting Started

### Prerequisites

-   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or newer.
-   **ImgBB API Key**: Register at [ImgBB](https://imgbb.com/) and obtain an API key.
-   **Application API Key**: For securing endpoints (configure in settings).
-   A REST client like [Postman](https://www.postman.com/) or `curl` for testing.

### Installation & Configuration

1.  **Clone the repository:**
    ```bash
    git clone https://codeberg.org/a1zek/StatImageGen.git
    cd StatImageGen
    ```

2.  **Configure API Keys:**
    Add your ImgBB API key and application API key to `appsettings.json`:
    ```json
    {
      "ImageApiSettings" : {
          "BaseUrl" : "https://api.imgbb.com",
          "ApiKey" : "7255a28abb46df17e068d6d603a4f2b9"
        },
        "Auth": {
          "ApiKey" : "7CB7C34516D0412E92B3F1D289082DDC"
        }, 
    }
    ```

3.  **Restore dependencies:**
    ```bash
    dotnet restore
    ```

4.  **Run the application:**
    ```bash
    dotnet run
    ```

5.  **Test the endpoint:**
    The application will start, and you can access the API at:
    `http://localhost:<port>/api/statistics-card`

## 🔗 API Endpoints

### 🔐 Authentication

Most endpoints are protected with **API Key authentication**. Include your API key in the request header:

```
X-API-Key: your_api_key_here
```

Or as specified in your application configuration.

### Health Check

| Method | Path          | Description                                  | Auth Required |
| :----- | :------------ | :------------------------------------------- | :------------ |
| `GET`  | `/api/health` | Health check endpoint for monitoring.        | No            |

**Example Request:**

```bash
curl -X GET "http://localhost:5000/api/health"
```

**Example Response:**

```json
{
  "status": "healthy",
  "timestamp": "2025-01-19T10:30:00Z"
}
```

### Statistics Card Generation

| Method | Path                     | Description                                  | Auth Required |
| :----- | :----------------------- | :------------------------------------------- | :------------ |
| `GET`  | `/api/statistics-card`   | Generates a user statistics card image.      | No            |

**Request Parameters:**

| Parameter    | Type     | Required | Description                                    |
| :----------- | :------- | :------- | :--------------------------------------------- |
| `UserId`     | `long`   | Yes      | Unique identifier for the user.                |
| `Username`   | `string` | Yes      | Display name of the user.                      |
| `UserAvatar` | `string` | Yes      | URL to the user's avatar image.                |
| `UserRole`   | `string` | Yes      | User's role or title (e.g., "Admin", "Member").|
| `AmountOfXp` | `uint`   | Yes      | Total experience points earned.                |
| `Level`      | `uint`   | Yes      | Current level of the user.                     |
| `MinLimit`   | `int`    | Yes      | Minimum XP required for current level.         |
| `MaxLimit`   | `int`    | Yes      | Maximum XP needed to reach next level.         |

**Example Request:**

```bash
curl -X GET "http://localhost:5000/api/statistics-card?UserId=123456789&Username=JohnDoe&UserAvatar=https://example.com/avatar.png&UserRole=Elite%20Member&AmountOfXp=5420&Level=15&MinLimit=5000&MaxLimit=6000"
```

**Example Response:**

```json
{
  "imageUrl": "https://i.ibb.co/xxxxxxx/statistics-card.png"
}
```

### Template Management

| Method   | Path                     | Description                                  | Auth Required |
| :------- | :----------------------- | :------------------------------------------- | :------------ |
| `GET`    | `/api/templates`         | Retrieves a paginated list of templates.     | Yes           |
| `UPDATE` | `/api/templates`         | Updates template information.                | Yes           |
| `DELETE` | `/api/templates`         | Deletes a specific template.                 | Yes           |

#### GET `/api/templates`

Retrieves all available templates with pagination support.

**Request Parameters:**

| Parameter    | Type   | Default | Description                                    |
| :----------- | :----- | :------ | :--------------------------------------------- |
| `pageSize`   | `int`  | 5       | Number of templates per page.                  |
| `pageNumber` | `int`  | 1       | Page number to retrieve.                       |
| `withHidden` | `bool` | true    | Include hidden templates in the response.      |

**Example Request:**

```bash
curl -X GET "http://localhost:5000/api/templates?pageSize=10&pageNumber=1&withHidden=false" \
  -H "X-API-Key: your_api_key_here"
```

#### UPDATE `/api/templates`

Updates information about an existing template.

**Request Parameters:**

| Parameter     | Type      | Required | Description                                    |
| :------------ | :-------- | :------- | :--------------------------------------------- |
| `Id`          | `long`    | Yes      | Template identifier.                           |
| `Description` | `string?` | No       | New description for the template.              |
| `IsHidden`    | `bool?`   | No       | Visibility status of the template.             |

**Example Request:**

```bash
curl -X UPDATE "http://localhost:5000/api/templates" \
  -H "Content-Type: application/json" \
  -H "X-API-Key: your_api_key_here" \
  -d '{"Id": 1, "Description": "Updated description", "IsHidden": false}'
```

#### DELETE `/api/templates`

Deletes a template by its ID.

**Request Parameters:**

| Parameter    | Type  | Required | Description                                    |
| :----------- | :---- | :------- | :--------------------------------------------- |
| `templateId` | `int` | Yes      | ID of the template to delete.                  |

**Example Request:**

```bash
curl -X DELETE "http://localhost:5000/api/templates?templateId=5" \
  -H "X-API-Key: your_api_key_here"
```

### User Templates

| Method | Path                                           | Description                                  | Auth Required |
| :----- | :--------------------------------------------- | :------------------------------------------- | :------------ |
| `POST` | `/api/user-templates`                          | Assigns a template to a user.                | Yes           |
| `PUT`  | `/api/user-templates/{userId}/change/{newTemplateId}` | Changes user's active template.     | Yes           |
| `GET`  | `/api/user-templates/{id}`                     | Gets all templates assigned to a user.       | Yes           |

#### POST `/api/user-templates`

Assigns a template to a specific user.

**Request Parameters:**

| Parameter    | Type   | Required | Default | Description                                    |
| :----------- | :----- | :------- | :------ | :--------------------------------------------- |
| `UserId`     | `long` | Yes      | -       | User identifier.                               |
| `TemplateId` | `long` | Yes      | -       | Template identifier to assign.                 |
| `ReplaceOld` | `bool` | No       | false   | Replace existing template assignment.          |

**Example Request:**

```bash
curl -X POST "http://localhost:5000/api/user-templates" \
  -H "Content-Type: application/json" \
  -H "X-API-Key: your_api_key_here" \
  -d '{"UserId": 123, "TemplateId": 5, "ReplaceOld": true}'
```

#### PUT `/api/user-templates/{userId}/change/{newTemplateId}`

Changes the active template for a user.

**Path Parameters:**

| Parameter       | Type   | Description                                    |
| :-------------- | :----- | :--------------------------------------------- |
| `userId`        | `long` | User identifier.                               |
| `newTemplateId` | `long` | New template ID to set as active.              |

**Example Request:**

```bash
curl -X PUT "http://localhost:5000/api/user-templates/123/change/7" \
  -H "X-API-Key: your_api_key_here"
```

#### GET `/api/user-templates/{id}`

Retrieves all templates assigned to a user with pagination.

**Path Parameters:**

| Parameter | Type   | Description                                    |
| :-------- | :----- | :--------------------------------------------- |
| `id`      | `long` | User identifier.                               |

**Example Request:**

```bash
curl -X GET "http://localhost:5000/api/user-templates/123" \
  -H "X-API-Key: your_api_key_here"
```

The returned URL can be used directly in:
-   Discord embeds (`embed.setImage(url)`)
-   HTML `<img>` tags
-   Forum signatures
-   Mobile applications

## 🎨 Customizing Templates

Templates are stored in the `Template` folder. Each template is an HTML file with embedded CSS that defines the card's appearance.

### Creating a New Template

1.  Create a new `.html` file in the `Template` folder.
2.  Use placeholders for dynamic content (e.g., `{{Username}}`, `{{Level}}`, `{{AmountOfXp}}`).
3.  Style the card using CSS within a `<style>` tag or inline styles.
4.  Update the application configuration to use the new template.

### Template Variables

Your HTML templates can use the following variables:
-   `{{UserId}}` - User's unique ID
-   `{{Username}}` - User's display name
-   `{{UserAvatar}}` - Avatar image URL
-   `{{UserRole}}` - User's role/title
-   `{{AmountOfXp}}` - Current XP amount
-   `{{Level}}` - User's level
-   `{{MinLimit}}` - XP required for current level
-   `{{MaxLimit}}` - XP needed for next level

## 🏛️ How It Works

1.  **Request Received**: API receives parameters for user statistics.
2.  **Template Loading**: The application loads an HTML template from the `Template` folder.
3.  **Data Injection**: User data is injected into the template, replacing placeholders.
4.  **HTML to Image**: PuppeteerSharp launches a headless browser and renders the HTML as a PNG image.
5.  **Upload to ImgBB**: The generated image is uploaded to ImgBB via their API.
6.  **URL Response**: The ImgBB image URL is returned to the client.

## 🔧 Configuration Options

### appsettings.json

```json
{
  "ImgBB": {
    "ApiKey": "your_imgbb_api_key_here",
    "UploadEndpoint": "https://api.imgbb.com/1/upload"
  },
  "Authentication": {
    "ApiKey": "your_secure_api_key_here"
  },
  "Puppeteer": {
    "HeadlessMode": true,
    "ViewportWidth": 800,
    "ViewportHeight": 400
  }
}
```

## 📊 Use Cases

-   **Discord Bots**: Generate rank cards for leveling systems.
-   **Gaming Communities**: Display player statistics in forums.
-   **Social Platforms**: Create shareable achievement cards.
-   **Web Applications**: Embed dynamic user profiles.
-   **Mobile Apps**: Display user stats without complex rendering logic.

## 🚀 Performance Tips

-   **Caching**: Implement caching for frequently requested cards to reduce rendering time.
-   **Template Optimization**: Keep templates lightweight; avoid heavy CSS frameworks.
-   **Puppeteer Reuse**: Reuse browser instances instead of launching new ones for each request.
-   **Rate Limiting**: Implement rate limiting to prevent abuse of the ImgBB API.

## 📝 Future Enhancements

-   [ ] Multiple template selection via API parameter
-   [ ] Image caching layer to reduce ImgBB requests
-   [ ] Support for additional image hosting providers
-   [ ] WebP format support for smaller file sizes
-   [ ] Built-in template editor interface
-   [ ] Batch image generation endpoint

## 📄 License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 🔗 Links

-   **Repository**: [https://codeberg.org/a1zek/StatImageGen](https://codeberg.org/a1zek/StatImageGen)
-   **ImgBB API Documentation**: [https://api.imgbb.com/](https://api.imgbb.com/)
-   **PuppeteerSharp**: [https://www.puppeteersharp.com/](https://www.puppeteersharp.com/)

---

**Made with ❤️ using .NET 8**