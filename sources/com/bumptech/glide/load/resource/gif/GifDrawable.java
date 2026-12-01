package com.bumptech.glide.load.resource.gif;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Paint;
import android.graphics.Rect;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.Drawable;
import android.view.Gravity;
import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import com.bumptech.glide.Glide;
import com.bumptech.glide.RequestManager;
import com.bumptech.glide.gifdecoder.GifDecoder;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import com.bumptech.glide.util.Preconditions;
import defpackage.dg0;
import defpackage.fg0;
import defpackage.gg0;
import defpackage.ig0;
import defpackage.jj1;
import defpackage.my1;
import java.nio.ByteBuffer;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GifDrawable extends Drawable implements gg0, Animatable, Animatable2Compat {
    public static final int LOOP_FOREVER = -1;
    public static final int LOOP_INTRINSIC = 0;
    public final dg0 a;
    public boolean b;
    public boolean c;
    public boolean d;
    public boolean e;
    public int f;
    public int g;
    public boolean h;
    public Paint i;
    public Rect j;
    public ArrayList k;

    public GifDrawable(Context context, GifDecoder gifDecoder, Transformation<Bitmap> transformation, int i, int i2, Bitmap bitmap) {
        this(new dg0(new ig0(Glide.get(context), gifDecoder, i, i2, transformation, bitmap)));
    }

    public final void a() {
        Preconditions.checkArgument(!this.d, "You cannot start a recycled Drawable. Ensure thatyou clear any references to the Drawable when clearing the corresponding request.");
        dg0 dg0Var = this.a;
        if (dg0Var.a.a.getFrameCount() == 1) {
            invalidateSelf();
            return;
        }
        if (this.b) {
            return;
        }
        this.b = true;
        ig0 ig0Var = dg0Var.a;
        ArrayList arrayList = ig0Var.c;
        if (ig0Var.k) {
            my1.k("Cannot subscribe to a cleared frame loader");
            return;
        }
        if (arrayList.contains(this)) {
            my1.k("Cannot subscribe twice in a row");
            return;
        }
        boolean zIsEmpty = arrayList.isEmpty();
        arrayList.add(this);
        if (zIsEmpty && !ig0Var.f) {
            ig0Var.f = true;
            ig0Var.k = false;
            ig0Var.a();
        }
        invalidateSelf();
    }

    public void clearAnimationCallbacks() {
        ArrayList arrayList = this.k;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public void draw(Canvas canvas) {
        if (this.d) {
            return;
        }
        if (this.h) {
            int intrinsicWidth = getIntrinsicWidth();
            int intrinsicHeight = getIntrinsicHeight();
            Rect bounds = getBounds();
            Rect rect = this.j;
            if (rect == null) {
                rect = new Rect();
                this.j = rect;
            }
            Gravity.apply(119, intrinsicWidth, intrinsicHeight, bounds, rect);
            this.h = false;
        }
        ig0 ig0Var = this.a.a;
        fg0 fg0Var = ig0Var.j;
        Bitmap bitmap = fg0Var != null ? fg0Var.g : ig0Var.m;
        Rect rect2 = this.j;
        if (rect2 == null) {
            rect2 = new Rect();
            this.j = rect2;
        }
        Paint paint = this.i;
        if (paint == null) {
            paint = new Paint(2);
            this.i = paint;
        }
        canvas.drawBitmap(bitmap, (Rect) null, rect2, paint);
    }

    public ByteBuffer getBuffer() {
        return this.a.a.a.getData().asReadOnlyBuffer();
    }

    @Override // android.graphics.drawable.Drawable
    public final Drawable.ConstantState getConstantState() {
        return this.a;
    }

    public Bitmap getFirstFrame() {
        return this.a.a.m;
    }

    public int getFrameCount() {
        return this.a.a.a.getFrameCount();
    }

    public int getFrameIndex() {
        fg0 fg0Var = this.a.a.j;
        if (fg0Var != null) {
            return fg0Var.e;
        }
        return -1;
    }

    public Transformation<Bitmap> getFrameTransformation() {
        return this.a.a.n;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        return this.a.a.r;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        return this.a.a.q;
    }

    @Override // android.graphics.drawable.Drawable
    public int getOpacity() {
        return -2;
    }

    public int getSize() {
        ig0 ig0Var = this.a.a;
        return ig0Var.a.getByteSize() + ig0Var.p;
    }

    @Override // android.graphics.drawable.Animatable
    public boolean isRunning() {
        return this.b;
    }

    @Override // android.graphics.drawable.Drawable
    public final void onBoundsChange(Rect rect) {
        super.onBoundsChange(rect);
        this.h = true;
    }

    @Override // defpackage.gg0
    public void onFrameReady() {
        Object callback = getCallback();
        while (callback instanceof Drawable) {
            callback = ((Drawable) callback).getCallback();
        }
        if (callback == null) {
            stop();
            invalidateSelf();
            return;
        }
        invalidateSelf();
        if (getFrameIndex() == getFrameCount() - 1) {
            this.f++;
        }
        int i = this.g;
        if (i == -1 || this.f < i) {
            return;
        }
        ArrayList arrayList = this.k;
        if (arrayList != null) {
            int size = arrayList.size();
            for (int i2 = 0; i2 < size; i2++) {
                ((Animatable2Compat.AnimationCallback) this.k.get(i2)).onAnimationEnd(this);
            }
        }
        stop();
    }

    public void recycle() {
        this.d = true;
        ig0 ig0Var = this.a.a;
        RequestManager requestManager = ig0Var.d;
        ig0Var.c.clear();
        Bitmap bitmap = ig0Var.m;
        if (bitmap != null) {
            ig0Var.e.put(bitmap);
            ig0Var.m = null;
        }
        ig0Var.f = false;
        fg0 fg0Var = ig0Var.j;
        if (fg0Var != null) {
            requestManager.clear(fg0Var);
            ig0Var.j = null;
        }
        fg0 fg0Var2 = ig0Var.l;
        if (fg0Var2 != null) {
            requestManager.clear(fg0Var2);
            ig0Var.l = null;
        }
        fg0 fg0Var3 = ig0Var.o;
        if (fg0Var3 != null) {
            requestManager.clear(fg0Var3);
            ig0Var.o = null;
        }
        ig0Var.a.clear();
        ig0Var.k = true;
    }

    public void registerAnimationCallback(Animatable2Compat.AnimationCallback animationCallback) {
        if (animationCallback == null) {
            return;
        }
        ArrayList arrayList = this.k;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.k = arrayList;
        }
        arrayList.add(animationCallback);
    }

    @Override // android.graphics.drawable.Drawable
    public void setAlpha(int i) {
        Paint paint = this.i;
        if (paint == null) {
            paint = new Paint(2);
            this.i = paint;
        }
        paint.setAlpha(i);
    }

    @Override // android.graphics.drawable.Drawable
    public void setColorFilter(ColorFilter colorFilter) {
        Paint paint = this.i;
        if (paint == null) {
            paint = new Paint(2);
            this.i = paint;
        }
        paint.setColorFilter(colorFilter);
    }

    public void setFrameTransformation(Transformation<Bitmap> transformation, Bitmap bitmap) {
        this.a.a.c(transformation, bitmap);
    }

    public void setLoopCount(int i) {
        if (i <= 0 && i != -1 && i != 0) {
            jj1.h("Loop count must be greater than 0, or equal to GlideDrawable.LOOP_FOREVER, or equal to GlideDrawable.LOOP_INTRINSIC");
        } else if (i != 0) {
            this.g = i;
        } else {
            int totalIterationCount = this.a.a.a.getTotalIterationCount();
            this.g = totalIterationCount != 0 ? totalIterationCount : -1;
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean setVisible(boolean z, boolean z2) {
        Preconditions.checkArgument(!this.d, "Cannot change the visibility of a recycled resource. Ensure that you unset the Drawable from your View before changing the View's visibility.");
        this.e = z;
        if (!z) {
            this.b = false;
            ig0 ig0Var = this.a.a;
            ArrayList arrayList = ig0Var.c;
            arrayList.remove(this);
            if (arrayList.isEmpty()) {
                ig0Var.f = false;
            }
        } else if (this.c) {
            a();
        }
        return super.setVisible(z, z2);
    }

    @Override // android.graphics.drawable.Animatable
    public void start() {
        this.c = true;
        this.f = 0;
        if (this.e) {
            a();
        }
    }

    public void startFromFirstFrame() {
        Preconditions.checkArgument(!this.b, "You cannot restart a currently running animation.");
        ig0 ig0Var = this.a.a;
        Preconditions.checkArgument(!ig0Var.f, "Can't restart a running animation");
        ig0Var.h = true;
        fg0 fg0Var = ig0Var.o;
        if (fg0Var != null) {
            ig0Var.d.clear(fg0Var);
            ig0Var.o = null;
        }
        start();
    }

    @Override // android.graphics.drawable.Animatable
    public void stop() {
        this.c = false;
        this.b = false;
        ig0 ig0Var = this.a.a;
        ArrayList arrayList = ig0Var.c;
        arrayList.remove(this);
        if (arrayList.isEmpty()) {
            ig0Var.f = false;
        }
    }

    public boolean unregisterAnimationCallback(Animatable2Compat.AnimationCallback animationCallback) {
        ArrayList arrayList = this.k;
        if (arrayList == null || animationCallback == null) {
            return false;
        }
        return arrayList.remove(animationCallback);
    }

    @Deprecated
    public GifDrawable(Context context, GifDecoder gifDecoder, BitmapPool bitmapPool, Transformation<Bitmap> transformation, int i, int i2, Bitmap bitmap) {
        this(context, gifDecoder, transformation, i, i2, bitmap);
    }

    public GifDrawable(dg0 dg0Var) {
        this.e = true;
        this.g = -1;
        this.a = (dg0) Preconditions.checkNotNull(dg0Var);
    }

    public GifDrawable(ig0 ig0Var, Paint paint) {
        this(new dg0(ig0Var));
        this.i = paint;
    }
}
