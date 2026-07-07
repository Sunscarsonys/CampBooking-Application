## Table `__EFMigrationsHistory`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `MigrationId` | `varchar` | Primary |
| `ProductVersion` | `varchar` |  |

## Table `AspNetRoles`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `text` | Primary |
| `Name` | `varchar` |  Nullable |
| `NormalizedName` | `varchar` |  Nullable |
| `ConcurrencyStamp` | `text` |  Nullable |

## Table `AspNetUsers`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `text` | Primary |
| `FullName` | `text` |  |
| `IsAdmin` | `bool` |  |
| `UserName` | `varchar` |  Nullable |
| `NormalizedUserName` | `varchar` |  Nullable |
| `Email` | `varchar` |  Nullable |
| `NormalizedEmail` | `varchar` |  Nullable |
| `EmailConfirmed` | `bool` |  |
| `PasswordHash` | `text` |  Nullable |
| `SecurityStamp` | `text` |  Nullable |
| `ConcurrencyStamp` | `text` |  Nullable |
| `PhoneNumber` | `text` |  Nullable |
| `PhoneNumberConfirmed` | `bool` |  |
| `TwoFactorEnabled` | `bool` |  |
| `LockoutEnd` | `timestamptz` |  Nullable |
| `LockoutEnabled` | `bool` |  |
| `AccessFailedCount` | `int4` |  |

## Table `Camps`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `int4` | Primary Identity |
| `Name` | `varchar` |  |
| `Description` | `varchar` |  |
| `Location` | `varchar` |  |
| `Capacity` | `int4` |  |
| `PricePerNight` | `numeric` |  |
| `ImageUrl` | `text` |  |
| `CreatedAt` | `timestamptz` |  |
| `UpdatedAt` | `timestamptz` |  Nullable |

## Table `Coupons`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `int4` | Primary Identity |
| `Code` | `text` |  |
| `DiscountAmount` | `numeric` |  |
| `MinimumStayNights` | `int4` |  |
| `IsActive` | `bool` |  |
| `CreatedAt` | `timestamptz` |  |
| `UpdatedAt` | `timestamptz` |  Nullable |

## Table `AspNetRoleClaims`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `int4` | Primary Identity |
| `RoleId` | `text` |  |
| `ClaimType` | `text` |  Nullable |
| `ClaimValue` | `text` |  Nullable |

## Table `AspNetUserClaims`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `int4` | Primary Identity |
| `UserId` | `text` |  |
| `ClaimType` | `text` |  Nullable |
| `ClaimValue` | `text` |  Nullable |

## Table `AspNetUserLogins`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `LoginProvider` | `text` | Primary |
| `ProviderKey` | `text` | Primary |
| `ProviderDisplayName` | `text` |  Nullable |
| `UserId` | `text` |  |

## Table `AspNetUserRoles`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `UserId` | `text` | Primary |
| `RoleId` | `text` | Primary |

## Table `AspNetUserTokens`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `UserId` | `text` | Primary |
| `LoginProvider` | `text` | Primary |
| `Name` | `text` | Primary |
| `Value` | `text` |  Nullable |

## Table `Bookings`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `int4` | Primary Identity |
| `BookingReference` | `varchar` |  |
| `CampId` | `int4` |  |
| `UserId` | `text` |  |
| `CheckInDate` | `date` |  |
| `CheckOutDate` | `date` |  |
| `TotalAmount` | `numeric` |  |
| `BillingAddress` | `varchar` |  |
| `PhoneNumber` | `varchar` |  |
| `Status` | `varchar` |  |
| `CreatedAt` | `timestamptz` |  |
| `UpdatedAt` | `timestamptz` |  Nullable |

## Table `Ratings`

### Columns

| Name | Type | Constraints |
|------|------|-------------|
| `Id` | `int4` | Primary Identity |
| `CampId` | `int4` |  |
| `UserId` | `text` |  |
| `Stars` | `int4` |  |
| `Review` | `varchar` |  Nullable |
| `CreatedAt` | `timestamptz` |  |
| `UpdatedAt` | `timestamptz` |  Nullable |

