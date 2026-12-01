package defpackage;

import android.graphics.Bitmap;
import android.graphics.BitmapShader;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.Rect;
import android.graphics.Shader;
import android.graphics.drawable.Drawable;
import android.view.View;
import android.widget.FrameLayout;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dn {
    public static final int BITMAP_SHADER = 0;
    public static final int CLIP_PATH = 1;
    public static final int REVEAL_ANIMATOR = 2;
    public static final int STRATEGY = 2;
    public final in a;
    public final FrameLayout b;
    public final Path c;
    public final Paint d;
    public final Paint e;
    public hn f;
    public Drawable g;
    public boolean h;
    public boolean i;

    /* JADX WARN: Multi-variable type inference failed */
    public dn(in inVar) {
        this.a = inVar;
        View view = (View) inVar;
        this.b = (FrameLayout) view;
        view.setWillNotDraw(false);
        this.c = new Path();
        this.d = new Paint(7);
        Paint paint = new Paint(1);
        this.e = paint;
        paint.setColor(0);
    }

    public final void a() {
        if (STRATEGY == 0) {
            this.h = true;
            this.i = false;
            FrameLayout frameLayout = this.b;
            frameLayout.buildDrawingCache();
            Bitmap drawingCache = frameLayout.getDrawingCache();
            if (drawingCache == null && frameLayout.getWidth() != 0 && frameLayout.getHeight() != 0) {
                drawingCache = Bitmap.createBitmap(frameLayout.getWidth(), frameLayout.getHeight(), Bitmap.Config.ARGB_8888);
                frameLayout.draw(new Canvas(drawingCache));
            }
            if (drawingCache != null) {
                Shader.TileMode tileMode = Shader.TileMode.CLAMP;
                this.d.setShader(new BitmapShader(drawingCache, tileMode, tileMode));
            }
            this.h = false;
            this.i = true;
        }
    }

    public final void b(Canvas canvas) {
        Canvas canvas2;
        Drawable drawable;
        boolean zD = d();
        in inVar = this.a;
        Paint paint = this.e;
        FrameLayout frameLayout = this.b;
        if (zD) {
            int i = STRATEGY;
            if (i == 0) {
                hn hnVar = this.f;
                canvas.drawCircle(hnVar.centerX, hnVar.centerY, hnVar.radius, this.d);
                if (e()) {
                    hn hnVar2 = this.f;
                    canvas.drawCircle(hnVar2.centerX, hnVar2.centerY, hnVar2.radius, paint);
                }
            } else if (i == 1) {
                int iSave = canvas.save();
                canvas.clipPath(this.c);
                inVar.c(canvas);
                if (e()) {
                    canvas.drawRect(qf.HUE_RED, qf.HUE_RED, frameLayout.getWidth(), frameLayout.getHeight(), paint);
                }
                canvas.restoreToCount(iSave);
            } else {
                if (i != 2) {
                    my1.k(b2.j(i, "Unsupported strategy "));
                    return;
                }
                inVar.c(canvas);
                if (e()) {
                    float width = frameLayout.getWidth();
                    float height = frameLayout.getHeight();
                    canvas2 = canvas;
                    canvas2.drawRect(qf.HUE_RED, qf.HUE_RED, width, height, paint);
                }
            }
            canvas2 = canvas;
        } else {
            inVar.c(canvas);
            if (e()) {
                float width2 = frameLayout.getWidth();
                float height2 = frameLayout.getHeight();
                canvas2 = canvas;
                canvas2.drawRect(qf.HUE_RED, qf.HUE_RED, width2, height2, paint);
            } else {
                canvas2 = canvas;
            }
        }
        if (this.h || (drawable = this.g) == null || this.f == null) {
            return;
        }
        Rect bounds = drawable.getBounds();
        float fWidth = this.f.centerX - (bounds.width() / 2.0f);
        float fHeight = this.f.centerY - (bounds.height() / 2.0f);
        canvas2.translate(fWidth, fHeight);
        this.g.draw(canvas2);
        canvas2.translate(-fWidth, -fHeight);
    }

    public final void c(hn hnVar) {
        FrameLayout frameLayout = this.b;
        if (hnVar == null) {
            this.f = null;
        } else {
            hn hnVar2 = this.f;
            if (hnVar2 == null) {
                this.f = new hn(hnVar);
            } else {
                float f = hnVar.centerX;
                float f2 = hnVar.centerY;
                float f3 = hnVar.radius;
                hnVar2.centerX = f;
                hnVar2.centerY = f2;
                hnVar2.radius = f3;
            }
            if (hnVar.radius + 1.0E-4f >= tx0.b(hnVar.centerX, hnVar.centerY, frameLayout.getWidth(), frameLayout.getHeight())) {
                this.f.radius = Float.MAX_VALUE;
            }
        }
        if (STRATEGY == 1) {
            Path path = this.c;
            path.rewind();
            hn hnVar3 = this.f;
            if (hnVar3 != null) {
                path.addCircle(hnVar3.centerX, hnVar3.centerY, hnVar3.radius, Path.Direction.CW);
            }
        }
        frameLayout.invalidate();
    }

    public final boolean d() {
        hn hnVar = this.f;
        boolean z = hnVar == null || hnVar.radius == Float.MAX_VALUE;
        if (STRATEGY == 0) {
            return !z && this.i;
        }
        return !z;
    }

    public final boolean e() {
        return (this.h || Color.alpha(this.e.getColor()) == 0) ? false : true;
    }
}
