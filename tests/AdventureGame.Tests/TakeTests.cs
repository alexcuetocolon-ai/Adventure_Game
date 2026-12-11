using Xunit;

namespace AdventureGame.Tests;

public class TakeTests
{
  [Fact]
  public void TryTake_CarriesOriginalItemsFromDifferentRooms()
  {
    Room entrance = new Room("Entrance", "The entrance.");
    Room gallery = new Room("Gallery", "A long gallery.");
    Room archive = new Room("Archive", "An archive.");
    entrance.Connect(Room.EAST, gallery);
    gallery.Connect(Room.NORTH, archive);

    Item coin = new Item("Old Coin", "A tarnished coin.");
    Item ring = new Item("Copper Ring", "A copper ring.");
    Item token = new Item("Brass Token", "A brass token.");
    gallery.PlaceItem(coin);
    gallery.PlaceItem(ring);
    archive.PlaceItem(token);

    Player player = new Player(entrance);
    Assert.True(player.TryMove(Room.EAST, out _));
    Assert.True(player.TryTake("old coin", out _));
    Assert.True(player.TryMove(Room.NORTH, out _));
    Assert.True(player.TryTake("BRASS TOKEN", out _));

    Assert.Same(ring, Assert.Single(gallery.Items));
    Assert.Empty(archive.Items);
    Assert.Equal(2, player.Inventory.Count);
    Assert.Same(coin, player.Inventory[0]);
    Assert.Same(token, player.Inventory[1]);
  }
  [Fact]
  public void TryTake_WithMatchingNamesTransfersTheFirstReference()
  {
    Room gallery = new Room("Gallery", "A long gallery.");
    Item firstCoin = new Item("Old Coin", "The first coin.");
    Item secondCoin = new Item("Old Coin", "The second coin.");
    gallery.PlaceItem(firstCoin);
    gallery.PlaceItem(secondCoin);

    Player player = new Player(gallery);

    Assert.Same(firstCoin, gallery.FindItem("old coin"));
    Assert.True(player.TryTake("OLD COIN", out _));

    Assert.Same(firstCoin, Assert.Single(player.Inventory));
    Assert.Same(secondCoin, Assert.Single(gallery.Items));
  }
  [Fact]
  public void TryDrop_PersistsThroughTravelAndCanBeRetaken()
  {
    Room gallery = new Room("Gallery", "A long gallery.");
    Room archive = new Room("Archive", "An archive.");
    gallery.Connect(Room.NORTH, archive);

    Item coin = new Item("Old Coin", "A tarnished coin.");
    gallery.PlaceItem(coin);
    Player player = new Player(gallery);

    Assert.True(player.TryTake("Old Coin", out _));
    Assert.Empty(gallery.Items);

    Assert.True(player.TryMove(Room.NORTH, out _));
    Assert.True(player.TryDrop("Old Coin", out _));
    Assert.Empty(player.Inventory);
    Assert.Same(coin, Assert.Single(archive.Items));

    Assert.True(player.TryMove(Room.SOUTH, out _));
    Assert.True(player.TryMove(Room.NORTH, out _));
    Assert.Same(coin, Assert.Single(archive.Items));

    Assert.True(player.TryTake("Old Coin", out _));
    Assert.Empty(archive.Items);
    Assert.Same(coin, Assert.Single(player.Inventory));
  }
  [Fact]
  public void RejectedTakeAndDrop_PreserveExistingState()
  {
    Room entrance = new Room("Entrance", "The entrance.");
    Room gallery = new Room("Gallery", "A long gallery.");
    entrance.Connect(Room.EAST, gallery);

    Item coin = new Item("Old Coin", "A tarnished coin.");
    gallery.PlaceItem(coin);
    Player player = new Player(entrance);

    Assert.False(player.TryTake("Old Coin", out _));
    Assert.False(player.TryTake("  ", out _));
    Assert.False(player.TryDrop(null!, out _));
    Assert.False(player.TryDrop("Old Coin", out _));
    Assert.Same(entrance, player.CurrentRoom);
    Assert.Empty(entrance.Items);
    Assert.Same(coin, Assert.Single(gallery.Items));
    Assert.Empty(player.Inventory);

    Assert.True(player.TryMove(Room.EAST, out _));
    Assert.True(player.TryTake("Old Coin", out _));
    Assert.False(player.TryTake("Old Coin", out _));
    Assert.Empty(gallery.Items);
    Assert.Same(coin, Assert.Single(player.Inventory));

    Assert.True(player.TryDrop("Old Coin", out _));
    Assert.False(player.TryDrop("Old Coin", out _));
    Assert.Same(gallery, player.CurrentRoom);
    Assert.Same(coin, Assert.Single(gallery.Items));
    Assert.Empty(player.Inventory);
  }
  [Fact]
  public void RetainedReadOnlyViews_ReflectCompletedTransfers()
  {
    Room gallery = new Room("Gallery", "A long gallery.");
    Item coin = new Item("Old Coin", "A tarnished coin.");
    gallery.PlaceItem(coin);
    Player player = new Player(gallery);

    IReadOnlyList<Item> roomView = gallery.Items;
    IReadOnlyList<Item> inventoryView = player.Inventory;

    Assert.True(player.TryTake("Old Coin", out _));
    Assert.Empty(roomView);
    Assert.Same(coin, Assert.Single(inventoryView));

    Assert.True(player.TryDrop("Old Coin", out _));
    Assert.Same(coin, Assert.Single(roomView));
    Assert.Empty(inventoryView);
  }
}