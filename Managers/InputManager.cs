using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AwakenedReality.Managers;

public class InputManager
{
    /// <summary>
    /// The direction in which the character is moving
    /// </summary>
    private Vector2 direction;
    public Vector2 Direction => direction;

    public Vector2 MouseVectorPosition  { get; private set;}
    public bool LeftButtonTapped { get; private set;}


    /// <summary>
    /// The state of a keyboard key
    /// </summary>
    private KeyboardState currentState;
    private MouseState CurrentMouseState;
    private MouseState PreviousMouseState;

    public void Update()
    {
        currentState = Keyboard.GetState();
        PreviousMouseState = CurrentMouseState;
        CurrentMouseState = Mouse.GetState();
        CheckMovementInput();
        CheckMousePosition();
        IsLeftButtonTapped();
    }

    private void CheckMovementInput()
    {   
        direction = Vector2.Zero;

        if (currentState.IsKeyDown(Keys.W))
        {
            direction.Y -= 1.0f;
        }
        else if (currentState.IsKeyDown(Keys.S))
        {
            direction.Y += 1.0f;
        }

        if (currentState.IsKeyDown(Keys.A))
        {
            direction.X -= 1.0f;
        }
        else if (currentState.IsKeyDown(Keys.D))
        {
            direction.X += 1.0f;
        }

        if (direction != Vector2.Zero)
            direction.Normalize();
            //Console.WriteLine("Ruch: ");
            //Console.WriteLine(direction); 
    }

    private void CheckMousePosition()
    {
        MouseVectorPosition = CurrentMouseState.Position.ToVector2();
        //Console.WriteLine("Mysz: ");
        //Console.WriteLine(MouseVectorPosition); 
    }

    private void IsLeftButtonTapped()
    {
        if(CurrentMouseState.LeftButton == ButtonState.Pressed && PreviousMouseState.LeftButton == ButtonState.Released)
        {
            LeftButtonTapped = true;
        }
        else
        {
            LeftButtonTapped = false;
        }
    }
}
