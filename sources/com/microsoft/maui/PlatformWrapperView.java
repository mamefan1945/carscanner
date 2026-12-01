package com.microsoft.maui;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BlurMaskFilter;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.Rect;
import android.graphics.Shader;
import android.graphics.drawable.Drawable;
import android.view.View;
import android.view.ViewParent;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import com.bumptech.glide.load.engine.cache.MemorySizeCalculator;
import defpackage.lt1;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class PlatformWrapperView extends PlatformContentViewGroup {
    private final BitmapPool bitmapPool;
    private boolean hasClip;
    private boolean hasShadow;
    private float offsetX;
    private float offsetY;
    private float radius;
    private Bitmap shadowBitmap;
    private float shadowBitmapX;
    private float shadowBitmapY;
    private Canvas shadowCanvas;
    private boolean shadowInvalidated;
    private Paint shadowPaint;
    private Shader shadowShader;
    private PlatformDrawableStyle shadowStyle;
    private final Rect viewBounds;

    public PlatformWrapperView(Context context) {
        super(context);
        this.shadowInvalidated = true;
        this.hasClip = false;
        this.hasShadow = false;
        this.offsetX = qf.HUE_RED;
        this.offsetY = qf.HUE_RED;
        this.radius = qf.HUE_RED;
        this.shadowStyle = new PlatformDrawableStyle();
        this.viewBounds = new Rect();
        if (lt1.l == null) {
            synchronized (lt1.class) {
                try {
                    if (lt1.l == null) {
                        Context applicationContext = context.getApplicationContext();
                        lt1 lt1Var = new lt1(new MemorySizeCalculator.Builder(applicationContext).build().getBitmapPoolSize());
                        lt1.l = lt1Var;
                        applicationContext.registerComponentCallbacks(lt1Var);
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        this.bitmapPool = lt1.l;
        setClipChildren(false);
        setWillNotDraw(true);
    }

    private int getRadiusSafeSpace() {
        return (int) (this.radius * 3.0f);
    }

    public final void a() {
        boolean z = this.shadowStyle.getPaintType() != 0;
        this.hasShadow = z;
        if (z) {
            this.shadowCanvas = new Canvas();
            Paint paint = new Paint();
            this.shadowPaint = paint;
            paint.setAntiAlias(true);
            this.shadowPaint.setDither(true);
            this.shadowPaint.setFilterBitmap(true);
            this.shadowPaint.setStyle(Paint.Style.FILL_AND_STROKE);
            if (this.radius > qf.HUE_RED) {
                this.shadowPaint.setMaskFilter(new BlurMaskFilter(this.radius, BlurMaskFilter.Blur.NORMAL));
            }
        } else {
            this.shadowPaint = null;
            this.shadowCanvas = null;
            Bitmap bitmap = this.shadowBitmap;
            if (bitmap != null) {
                this.bitmapPool.put(bitmap);
                this.shadowBitmap = null;
            }
        }
        this.shadowInvalidated = true;
        invalidate();
    }

    @Override // com.microsoft.maui.PlatformContentViewGroup, android.view.ViewGroup, android.view.View
    public void dispatchDraw(Canvas canvas) {
        if (this.shadowStyle.getPaintType() != 0) {
            int iWidth = this.viewBounds.width();
            int iHeight = this.viewBounds.height();
            if (getChildCount() > 0) {
                View childAt = getChildAt(0);
                if (iWidth == 0) {
                    iWidth = childAt.getMeasuredWidth();
                }
                if (iHeight == 0) {
                    iHeight = childAt.getMeasuredHeight();
                }
            }
            if (iWidth > 0 && iHeight > 0) {
                drawShadow(canvas, iWidth, iHeight);
            }
        }
        super.dispatchDraw(canvas);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void drawShadow(Canvas canvas, int i, int i2) {
        if (getChildCount() > 0) {
            View childAt = getChildAt(0);
            Drawable background = childAt.getBackground();
            if (background != 0 && (background instanceof PlatformShadowDrawable)) {
                PlatformShadowDrawable platformShadowDrawable = (PlatformShadowDrawable) background;
                if (platformShadowDrawable.canDrawShadow()) {
                    background.setBounds(0, 0, childAt.getRight() - childAt.getLeft(), childAt.getBottom() - childAt.getTop());
                    int radiusSafeSpace = getRadiusSafeSpace();
                    this.shadowStyle.applyStyle(this.shadowPaint, i + radiusSafeSpace, radiusSafeSpace + i2, null);
                    Path clipPath = this.hasClip ? getClipPath(i, i2) : null;
                    canvas.save();
                    canvas.translate(this.offsetX, this.offsetY);
                    platformShadowDrawable.drawShadow(canvas, this.shadowPaint, clipPath);
                    canvas.restore();
                    return;
                }
            }
            if (this.shadowInvalidated) {
                this.shadowInvalidated = false;
                int radiusSafeSpace2 = getRadiusSafeSpace();
                int iCeil = (int) (Math.ceil(((double) (i + radiusSafeSpace2)) / 48.0d) * 48.0d);
                int iCeil2 = (int) (Math.ceil(((double) (radiusSafeSpace2 + i2)) / 48.0d) * 48.0d);
                int i3 = (iCeil - i) / 2;
                int i4 = (iCeil2 - i2) / 2;
                Bitmap bitmap = this.shadowBitmap;
                if (bitmap == null) {
                    this.shadowBitmap = this.bitmapPool.get(iCeil, iCeil2, Bitmap.Config.ARGB_8888);
                } else if (bitmap.getWidth() == iCeil && this.shadowBitmap.getHeight() == iCeil2) {
                    this.shadowBitmap.eraseColor(0);
                } else {
                    this.bitmapPool.put(this.shadowBitmap);
                    this.shadowBitmap = this.bitmapPool.get(iCeil, iCeil2, Bitmap.Config.ARGB_8888);
                }
                this.shadowCanvas.setBitmap(this.shadowBitmap);
                Bitmap bitmap2 = this.bitmapPool.get((int) (Math.ceil(((double) i) / 48.0d) * 48.0d), (int) (Math.ceil(((double) i2) / 48.0d) * 48.0d), Bitmap.Config.ALPHA_8);
                super.dispatchDraw(new Canvas(bitmap2));
                this.shadowStyle.applyStyle(this.shadowPaint, iCeil, iCeil2, null);
                float f = i3;
                float f2 = i4;
                this.shadowCanvas.drawBitmap(bitmap2, f, f2, this.shadowPaint);
                this.bitmapPool.put(bitmap2);
                this.shadowBitmapX = this.offsetX - f;
                this.shadowBitmapY = this.offsetY - f2;
            }
            canvas.drawBitmap(this.shadowBitmap, this.shadowBitmapX, this.shadowBitmapY, (Paint) null);
        }
    }

    @Override // android.view.View
    public void invalidate() {
        super.invalidate();
        this.shadowInvalidated = true;
    }

    @Override // android.view.ViewGroup, android.view.ViewParent
    public ViewParent invalidateChildInParent(int[] iArr, Rect rect) {
        if (this.hasShadow) {
            invalidate();
        }
        return super.invalidateChildInParent(iArr, rect);
    }

    @Override // android.view.ViewGroup, android.view.ViewParent
    public void onDescendantInvalidated(View view, View view2) {
        super.onDescendantInvalidated(view, view2);
        if (shouldInvalidateShadow(view, view2)) {
            invalidate();
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        this.shadowInvalidated = true;
        Bitmap bitmap = this.shadowBitmap;
        if (bitmap != null) {
            this.bitmapPool.put(bitmap);
            this.shadowBitmap = null;
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        this.shadowInvalidated = true;
    }

    @Override // android.view.View
    public void onMeasure(int i, int i2) {
        if (getChildCount() == 0) {
            super.onMeasure(i, i2);
            return;
        }
        View childAt = getChildAt(0);
        this.viewBounds.set(0, 0, View.MeasureSpec.getSize(i), View.MeasureSpec.getSize(i2));
        childAt.measure(i, i2);
        setMeasuredDimension(childAt.getMeasuredWidth(), childAt.getMeasuredHeight());
    }

    @Override // android.view.View, android.view.ViewParent
    public void requestLayout() {
        super.requestLayout();
        this.shadowInvalidated = true;
    }

    @Override // com.microsoft.maui.PlatformContentViewGroup
    public void setHasClip(boolean z) {
        super.setHasClip(z);
        this.hasClip = z;
        this.shadowInvalidated = true;
    }

    public final void setLinearGradientShadow(float f, float f2, float f3, float f4, float f5, float f6, float f7, int[] iArr, float[] fArr) {
        this.radius = f;
        this.offsetX = f2;
        this.offsetY = f3;
        this.shadowStyle.setStyle(2, 0, iArr, fArr, new float[]{f4, f5, f6, f7});
        a();
    }

    public final void setNoShadow() {
        this.radius = qf.HUE_RED;
        this.offsetX = qf.HUE_RED;
        this.offsetY = qf.HUE_RED;
        this.shadowStyle.setStyle(0, 0, null, null, null);
        a();
    }

    public final void setRadialGradientShadow(float f, float f2, float f3, float f4, float f5, float f6, int[] iArr, float[] fArr) {
        this.radius = f;
        this.offsetX = f2;
        this.offsetY = f3;
        this.shadowStyle.setStyle(3, 0, iArr, fArr, new float[]{f4, f5, f6});
        a();
    }

    public final void setSolidShadow(float f, float f2, float f3, int i) {
        this.radius = f;
        this.offsetX = f2;
        this.offsetY = f3;
        this.shadowStyle.setStyle(1, i, null, null, null);
        a();
    }

    public final boolean shouldInvalidateShadow(View view, View view2) {
        return this.hasShadow && view == view2;
    }
}
