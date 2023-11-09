from app import app, load

if __name__ == '__main__':
    load()
    app.run(debug=True, port=5001)
