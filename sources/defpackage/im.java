package defpackage;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Outline;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.PointF;
import android.graphics.PorterDuff;
import android.graphics.PorterDuffColorFilter;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.graphics.drawable.ShapeDrawable;
import android.graphics.drawable.shapes.OvalShape;
import android.text.SpannableStringBuilder;
import android.text.TextPaint;
import android.text.TextUtils;
import android.util.AttributeSet;
import androidx.core.graphics.ColorUtils;
import androidx.core.graphics.drawable.DrawableCompat;
import com.google.android.material.chip.Chip;
import com.google.android.material.shape.MaterialShapeDrawable;
import java.lang.ref.WeakReference;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class im extends MaterialShapeDrawable implements Drawable.Callback, r12 {
    public static final int[] H0 = {R.attr.state_enabled};
    public static final ShapeDrawable I0 = new ShapeDrawable(new OvalShape());
    public float A;
    public boolean A0;
    public float B;
    public ColorStateList B0;
    public ColorStateList C;
    public WeakReference C0;
    public float D;
    public TextUtils.TruncateAt D0;
    public ColorStateList E;
    public boolean E0;
    public CharSequence F;
    public int F0;
    public boolean G;
    public boolean G0;
    public Drawable H;
    public ColorStateList I;
    public float J;
    public boolean K;
    public boolean L;
    public Drawable M;
    public RippleDrawable N;
    public ColorStateList O;
    public float P;
    public SpannableStringBuilder Q;
    public boolean R;
    public boolean S;
    public Drawable T;
    public ColorStateList U;
    public x11 V;
    public x11 W;
    public float X;
    public float Y;
    public float Z;
    public float a0;
    public float b0;
    public float c0;
    public float d0;
    public float e0;
    public final Context f0;
    public final Paint g0;
    public final Paint.FontMetrics h0;
    public final RectF i0;
    public final PointF j0;
    public final Path k0;
    public final s12 l0;
    public int m0;
    public int n0;
    public int o0;
    public int p0;
    public int q0;
    public int r0;
    public boolean s0;
    public int t0;
    public int u0;
    public ColorFilter v0;
    public PorterDuffColorFilter w0;
    public ColorStateList x0;
    public ColorStateList y;
    public PorterDuff.Mode y0;
    public ColorStateList z;
    public int[] z0;

    public im(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i, Chip.t);
        this.B = -1.0f;
        this.g0 = new Paint(1);
        this.h0 = new Paint.FontMetrics();
        this.i0 = new RectF();
        this.j0 = new PointF();
        this.k0 = new Path();
        this.u0 = p11.ACTION_MASK;
        this.y0 = PorterDuff.Mode.SRC_IN;
        this.C0 = new WeakReference(null);
        initializeElevationOverlay(context);
        this.f0 = context;
        s12 s12Var = new s12(this);
        this.l0 = s12Var;
        this.F = "";
        s12Var.a.density = context.getResources().getDisplayMetrics().density;
        int[] iArr = H0;
        setState(iArr);
        if (!Arrays.equals(this.z0, iArr)) {
            this.z0 = iArr;
            if (M()) {
                p(getState(), iArr);
            }
        }
        this.E0 = true;
        if (bm1.USE_FRAMEWORK_RIPPLE) {
            I0.setTint(-1);
        }
    }

    public static void N(Drawable drawable) {
        if (drawable != null) {
            drawable.setCallback(null);
        }
    }

    public static boolean m(ColorStateList colorStateList) {
        return colorStateList != null && colorStateList.isStateful();
    }

    public static boolean n(Drawable drawable) {
        return drawable != null && drawable.isStateful();
    }

    public final void A(float f) {
        if (this.D != f) {
            this.D = f;
            this.g0.setStrokeWidth(f);
            if (this.G0) {
                super.setStrokeWidth(f);
            }
            invalidateSelf();
        }
    }

    public final void B(Drawable drawable) {
        Drawable drawable2 = this.M;
        Drawable drawableUnwrap = drawable2 != null ? DrawableCompat.unwrap(drawable2) : null;
        if (drawableUnwrap != drawable) {
            float fK = k();
            this.M = drawable != null ? DrawableCompat.wrap(drawable).mutate() : null;
            if (bm1.USE_FRAMEWORK_RIPPLE) {
                this.N = new RippleDrawable(bm1.c(this.E), this.M, I0);
            }
            float fK2 = k();
            N(drawableUnwrap);
            if (M()) {
                h(this.M);
            }
            invalidateSelf();
            if (fK != fK2) {
                o();
            }
        }
    }

    public final void C(float f) {
        if (this.d0 != f) {
            this.d0 = f;
            invalidateSelf();
            if (M()) {
                o();
            }
        }
    }

    public final void D(float f) {
        if (this.P != f) {
            this.P = f;
            invalidateSelf();
            if (M()) {
                o();
            }
        }
    }

    public final void E(float f) {
        if (this.c0 != f) {
            this.c0 = f;
            invalidateSelf();
            if (M()) {
                o();
            }
        }
    }

    public final void F(ColorStateList colorStateList) {
        if (this.O != colorStateList) {
            this.O = colorStateList;
            if (M()) {
                DrawableCompat.setTintList(this.M, colorStateList);
            }
            onStateChange(getState());
        }
    }

    public final void G(boolean z) {
        if (this.L != z) {
            boolean zM = M();
            this.L = z;
            boolean zM2 = M();
            if (zM != zM2) {
                Drawable drawable = this.M;
                if (zM2) {
                    h(drawable);
                } else {
                    N(drawable);
                }
                invalidateSelf();
                o();
            }
        }
    }

    public final void H(float f) {
        if (this.Z != f) {
            float fJ = j();
            this.Z = f;
            float fJ2 = j();
            invalidateSelf();
            if (fJ != fJ2) {
                o();
            }
        }
    }

    public final void I(float f) {
        if (this.Y != f) {
            float fJ = j();
            this.Y = f;
            float fJ2 = j();
            invalidateSelf();
            if (fJ != fJ2) {
                o();
            }
        }
    }

    public final void J(ColorStateList colorStateList) {
        if (this.E != colorStateList) {
            this.E = colorStateList;
            this.B0 = this.A0 ? bm1.c(colorStateList) : null;
            onStateChange(getState());
        }
    }

    public final boolean K() {
        return this.S && this.T != null && this.s0;
    }

    public final boolean L() {
        return this.G && this.H != null;
    }

    public final boolean M() {
        return this.L && this.M != null;
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void draw(Canvas canvas) {
        int i;
        Canvas canvas2;
        int iSaveLayerAlpha;
        int i2;
        Rect bounds = getBounds();
        if (bounds.isEmpty() || (i = this.u0) == 0) {
            return;
        }
        if (i < 255) {
            canvas2 = canvas;
            iSaveLayerAlpha = canvas2.saveLayerAlpha(bounds.left, bounds.top, bounds.right, bounds.bottom, i);
        } else {
            canvas2 = canvas;
            iSaveLayerAlpha = 0;
        }
        boolean z = this.G0;
        Paint paint = this.g0;
        RectF rectF = this.i0;
        if (!z) {
            paint.setColor(this.m0);
            paint.setStyle(Paint.Style.FILL);
            rectF.set(bounds);
            canvas2.drawRoundRect(rectF, l(), l(), paint);
        }
        if (!this.G0) {
            paint.setColor(this.n0);
            paint.setStyle(Paint.Style.FILL);
            ColorFilter colorFilter = this.v0;
            if (colorFilter == null) {
                colorFilter = this.w0;
            }
            paint.setColorFilter(colorFilter);
            rectF.set(bounds);
            canvas2.drawRoundRect(rectF, l(), l(), paint);
        }
        if (this.G0) {
            super.draw(canvas);
        }
        if (this.D > qf.HUE_RED && !this.G0) {
            paint.setColor(this.p0);
            paint.setStyle(Paint.Style.STROKE);
            if (!this.G0) {
                ColorFilter colorFilter2 = this.v0;
                if (colorFilter2 == null) {
                    colorFilter2 = this.w0;
                }
                paint.setColorFilter(colorFilter2);
            }
            float f = bounds.left;
            float f2 = this.D / 2.0f;
            rectF.set(f + f2, bounds.top + f2, bounds.right - f2, bounds.bottom - f2);
            float f3 = this.B - (this.D / 2.0f);
            canvas2.drawRoundRect(rectF, f3, f3, paint);
        }
        paint.setColor(this.q0);
        paint.setStyle(Paint.Style.FILL);
        rectF.set(bounds);
        if (this.G0) {
            RectF rectF2 = new RectF(bounds);
            Path path = this.k0;
            calculatePathForSize(rectF2, path);
            super.drawShape(canvas2, paint, path, getBoundsAsRectF());
        } else {
            canvas2.drawRoundRect(rectF, l(), l(), paint);
        }
        if (L()) {
            i(bounds, rectF);
            float f4 = rectF.left;
            float f5 = rectF.top;
            canvas2.translate(f4, f5);
            this.H.setBounds(0, 0, (int) rectF.width(), (int) rectF.height());
            this.H.draw(canvas2);
            canvas2.translate(-f4, -f5);
        }
        if (K()) {
            i(bounds, rectF);
            float f6 = rectF.left;
            float f7 = rectF.top;
            canvas2.translate(f6, f7);
            this.T.setBounds(0, 0, (int) rectF.width(), (int) rectF.height());
            this.T.draw(canvas2);
            canvas2.translate(-f6, -f7);
        }
        if (this.E0 && this.F != null) {
            PointF pointF = this.j0;
            pointF.set(qf.HUE_RED, qf.HUE_RED);
            Paint.Align align = Paint.Align.LEFT;
            CharSequence charSequence = this.F;
            s12 s12Var = this.l0;
            if (charSequence != null) {
                float fJ = j() + this.X + this.a0;
                if (DrawableCompat.getLayoutDirection(this) == 0) {
                    pointF.x = bounds.left + fJ;
                } else {
                    pointF.x = bounds.right - fJ;
                    align = Paint.Align.RIGHT;
                }
                float fCenterY = bounds.centerY();
                TextPaint textPaint = s12Var.a;
                Paint.FontMetrics fontMetrics = this.h0;
                textPaint.getFontMetrics(fontMetrics);
                pointF.y = fCenterY - ((fontMetrics.descent + fontMetrics.ascent) / 2.0f);
            }
            rectF.setEmpty();
            if (this.F != null) {
                float fJ2 = j() + this.X + this.a0;
                float fK = k() + this.e0 + this.b0;
                int layoutDirection = DrawableCompat.getLayoutDirection(this);
                int i3 = bounds.left;
                if (layoutDirection == 0) {
                    rectF.left = i3 + fJ2;
                    rectF.right = bounds.right - fK;
                } else {
                    rectF.left = i3 + fK;
                    rectF.right = bounds.right - fJ2;
                }
                rectF.top = bounds.top;
                rectF.bottom = bounds.bottom;
            }
            k12 k12Var = s12Var.g;
            TextPaint textPaint2 = s12Var.a;
            if (k12Var != null) {
                textPaint2.drawableState = getState();
                s12Var.g.e(this.f0, textPaint2, s12Var.b);
            }
            textPaint2.setTextAlign(align);
            boolean z2 = Math.round(s12Var.a(this.F.toString())) > Math.round(rectF.width());
            if (z2) {
                int iSave = canvas2.save();
                canvas2.clipRect(rectF);
                i2 = iSave;
            } else {
                i2 = 0;
            }
            CharSequence charSequenceEllipsize = this.F;
            if (z2 && this.D0 != null) {
                charSequenceEllipsize = TextUtils.ellipsize(charSequenceEllipsize, textPaint2, rectF.width(), this.D0);
            }
            canvas2.drawText(charSequenceEllipsize, 0, charSequenceEllipsize.length(), pointF.x, pointF.y, textPaint2);
            if (z2) {
                canvas2.restoreToCount(i2);
            }
        }
        if (M()) {
            rectF.setEmpty();
            if (M()) {
                float f8 = this.e0 + this.d0;
                if (DrawableCompat.getLayoutDirection(this) == 0) {
                    float f9 = bounds.right - f8;
                    rectF.right = f9;
                    rectF.left = f9 - this.P;
                } else {
                    float f10 = bounds.left + f8;
                    rectF.left = f10;
                    rectF.right = f10 + this.P;
                }
                float fExactCenterY = bounds.exactCenterY();
                float f11 = this.P;
                float f12 = fExactCenterY - (f11 / 2.0f);
                rectF.top = f12;
                rectF.bottom = f12 + f11;
            }
            float f13 = rectF.left;
            float f14 = rectF.top;
            canvas2.translate(f13, f14);
            this.M.setBounds(0, 0, (int) rectF.width(), (int) rectF.height());
            if (bm1.USE_FRAMEWORK_RIPPLE) {
                this.N.setBounds(this.M.getBounds());
                this.N.jumpToCurrentState();
                this.N.draw(canvas2);
            } else {
                this.M.draw(canvas2);
            }
            canvas2.translate(-f13, -f14);
        }
        if (this.u0 < 255) {
            canvas2.restoreToCount(iSaveLayerAlpha);
        }
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final int getAlpha() {
        return this.u0;
    }

    @Override // android.graphics.drawable.Drawable
    public final ColorFilter getColorFilter() {
        return this.v0;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        return (int) this.A;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        return Math.min(Math.round(k() + this.l0.a(this.F.toString()) + j() + this.X + this.a0 + this.b0 + this.e0), this.F0);
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final int getOpacity() {
        return -3;
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void getOutline(Outline outline) {
        Outline outline2;
        if (this.G0) {
            super.getOutline(outline);
            return;
        }
        Rect bounds = getBounds();
        if (bounds.isEmpty()) {
            outline2 = outline;
            outline2.setRoundRect(0, 0, getIntrinsicWidth(), (int) this.A, this.B);
        } else {
            outline.setRoundRect(bounds, this.B);
            outline2 = outline;
        }
        outline2.setAlpha(this.u0 / 255.0f);
    }

    public final void h(Drawable drawable) {
        if (drawable == null) {
            return;
        }
        drawable.setCallback(this);
        DrawableCompat.setLayoutDirection(drawable, DrawableCompat.getLayoutDirection(this));
        drawable.setLevel(getLevel());
        drawable.setVisible(isVisible(), false);
        if (drawable == this.M) {
            if (drawable.isStateful()) {
                drawable.setState(this.z0);
            }
            DrawableCompat.setTintList(drawable, this.O);
            return;
        }
        Drawable drawable2 = this.H;
        if (drawable == drawable2 && this.K) {
            DrawableCompat.setTintList(drawable2, this.I);
        }
        if (drawable.isStateful()) {
            drawable.setState(getState());
        }
    }

    public final void i(Rect rect, RectF rectF) {
        rectF.setEmpty();
        if (L() || K()) {
            float f = this.X + this.Y;
            Drawable drawable = this.s0 ? this.T : this.H;
            float intrinsicWidth = this.J;
            if (intrinsicWidth <= qf.HUE_RED && drawable != null) {
                intrinsicWidth = drawable.getIntrinsicWidth();
            }
            if (DrawableCompat.getLayoutDirection(this) == 0) {
                float f2 = rect.left + f;
                rectF.left = f2;
                rectF.right = f2 + intrinsicWidth;
            } else {
                float f3 = rect.right - f;
                rectF.right = f3;
                rectF.left = f3 - intrinsicWidth;
            }
            Drawable drawable2 = this.s0 ? this.T : this.H;
            float fCeil = this.J;
            if (fCeil <= qf.HUE_RED && drawable2 != null) {
                fCeil = (float) Math.ceil(vd2.c(this.f0, 24));
                if (drawable2.getIntrinsicHeight() <= fCeil) {
                    fCeil = drawable2.getIntrinsicHeight();
                }
            }
            float fExactCenterY = rect.exactCenterY() - (fCeil / 2.0f);
            rectF.top = fExactCenterY;
            rectF.bottom = fExactCenterY + fCeil;
        }
    }

    @Override // android.graphics.drawable.Drawable.Callback
    public final void invalidateDrawable(Drawable drawable) {
        Drawable.Callback callback = getCallback();
        if (callback != null) {
            callback.invalidateDrawable(this);
        }
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final boolean isStateful() {
        ColorStateList colorStateList;
        if (m(this.y) || m(this.z) || m(this.C)) {
            return true;
        }
        if (this.A0 && m(this.B0)) {
            return true;
        }
        k12 k12Var = this.l0.g;
        if (k12Var == null || (colorStateList = k12Var.a) == null || !colorStateList.isStateful()) {
            return (this.S && this.T != null && this.R) || n(this.H) || n(this.T) || m(this.x0);
        }
        return true;
    }

    public final float j() {
        if (!L() && !K()) {
            return qf.HUE_RED;
        }
        float f = this.Y;
        Drawable drawable = this.s0 ? this.T : this.H;
        float intrinsicWidth = this.J;
        if (intrinsicWidth <= qf.HUE_RED && drawable != null) {
            intrinsicWidth = drawable.getIntrinsicWidth();
        }
        return intrinsicWidth + f + this.Z;
    }

    public final float k() {
        return M() ? this.c0 + this.P + this.d0 : qf.HUE_RED;
    }

    public final float l() {
        return this.G0 ? getTopLeftCornerResolvedSize() : this.B;
    }

    public final void o() {
        hm hmVar = (hm) this.C0.get();
        if (hmVar != null) {
            Chip chip = (Chip) hmVar;
            chip.c(chip.m);
            chip.requestLayout();
            chip.invalidateOutline();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean onLayoutDirectionChanged(int i) {
        boolean zOnLayoutDirectionChanged = super.onLayoutDirectionChanged(i);
        if (L()) {
            zOnLayoutDirectionChanged |= DrawableCompat.setLayoutDirection(this.H, i);
        }
        if (K()) {
            zOnLayoutDirectionChanged |= DrawableCompat.setLayoutDirection(this.T, i);
        }
        if (M()) {
            zOnLayoutDirectionChanged |= DrawableCompat.setLayoutDirection(this.M, i);
        }
        if (!zOnLayoutDirectionChanged) {
            return true;
        }
        invalidateSelf();
        return true;
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean onLevelChange(int i) {
        boolean zOnLevelChange = super.onLevelChange(i);
        if (L()) {
            zOnLevelChange |= this.H.setLevel(i);
        }
        if (K()) {
            zOnLevelChange |= this.T.setLevel(i);
        }
        if (M()) {
            zOnLevelChange |= this.M.setLevel(i);
        }
        if (zOnLevelChange) {
            invalidateSelf();
        }
        return zOnLevelChange;
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final boolean onStateChange(int[] iArr) {
        if (this.G0) {
            super.onStateChange(iArr);
        }
        return p(iArr, this.z0);
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, defpackage.r12
    public final void onTextSizeChange() {
        o();
        invalidateSelf();
    }

    public final boolean p(int[] iArr, int[] iArr2) {
        boolean z;
        boolean z2;
        ColorStateList colorStateList;
        boolean zOnStateChange = super.onStateChange(iArr);
        ColorStateList colorStateList2 = this.y;
        int iCompositeElevationOverlayIfNeeded = compositeElevationOverlayIfNeeded(colorStateList2 != null ? colorStateList2.getColorForState(iArr, this.m0) : 0);
        boolean state = true;
        if (this.m0 != iCompositeElevationOverlayIfNeeded) {
            this.m0 = iCompositeElevationOverlayIfNeeded;
            zOnStateChange = true;
        }
        ColorStateList colorStateList3 = this.z;
        int iCompositeElevationOverlayIfNeeded2 = compositeElevationOverlayIfNeeded(colorStateList3 != null ? colorStateList3.getColorForState(iArr, this.n0) : 0);
        if (this.n0 != iCompositeElevationOverlayIfNeeded2) {
            this.n0 = iCompositeElevationOverlayIfNeeded2;
            zOnStateChange = true;
        }
        int iCompositeColors = ColorUtils.compositeColors(iCompositeElevationOverlayIfNeeded2, iCompositeElevationOverlayIfNeeded);
        if ((this.o0 != iCompositeColors) | (getFillColor() == null)) {
            this.o0 = iCompositeColors;
            setFillColor(ColorStateList.valueOf(iCompositeColors));
            zOnStateChange = true;
        }
        ColorStateList colorStateList4 = this.C;
        int colorForState = colorStateList4 != null ? colorStateList4.getColorForState(iArr, this.p0) : 0;
        if (this.p0 != colorForState) {
            this.p0 = colorForState;
            zOnStateChange = true;
        }
        int colorForState2 = (this.B0 == null || !bm1.d(iArr)) ? 0 : this.B0.getColorForState(iArr, this.q0);
        if (this.q0 != colorForState2) {
            this.q0 = colorForState2;
            if (this.A0) {
                zOnStateChange = true;
            }
        }
        k12 k12Var = this.l0.g;
        int colorForState3 = (k12Var == null || (colorStateList = k12Var.a) == null) ? 0 : colorStateList.getColorForState(iArr, this.r0);
        if (this.r0 != colorForState3) {
            this.r0 = colorForState3;
            zOnStateChange = true;
        }
        int[] state2 = getState();
        if (state2 != null) {
            int length = state2.length;
            int i = 0;
            while (true) {
                if (i < length) {
                    if (state2[i] != 16842912) {
                        i++;
                    } else if (this.R) {
                        z = true;
                        break;
                    }
                }
                z = false;
                break;
            }
        } else {
            z = false;
            break;
        }
        if (this.s0 == z || this.T == null) {
            z2 = false;
        } else {
            float fJ = j();
            this.s0 = z;
            if (fJ != j()) {
                zOnStateChange = true;
                z2 = true;
            } else {
                z2 = false;
                zOnStateChange = true;
            }
        }
        ColorStateList colorStateList5 = this.x0;
        int colorForState4 = colorStateList5 != null ? colorStateList5.getColorForState(iArr, this.t0) : 0;
        if (this.t0 != colorForState4) {
            this.t0 = colorForState4;
            ColorStateList colorStateList6 = this.x0;
            PorterDuff.Mode mode = this.y0;
            this.w0 = (colorStateList6 == null || mode == null) ? null : new PorterDuffColorFilter(colorStateList6.getColorForState(getState(), 0), mode);
        } else {
            state = zOnStateChange;
        }
        if (n(this.H)) {
            state |= this.H.setState(iArr);
        }
        if (n(this.T)) {
            state |= this.T.setState(iArr);
        }
        if (n(this.M)) {
            int[] iArr3 = new int[iArr.length + iArr2.length];
            System.arraycopy(iArr, 0, iArr3, 0, iArr.length);
            System.arraycopy(iArr2, 0, iArr3, iArr.length, iArr2.length);
            state |= this.M.setState(iArr3);
        }
        if (bm1.USE_FRAMEWORK_RIPPLE && n(this.N)) {
            state |= this.N.setState(iArr2);
        }
        if (state) {
            invalidateSelf();
        }
        if (z2) {
            o();
        }
        return state;
    }

    public final void q(boolean z) {
        if (this.R != z) {
            this.R = z;
            float fJ = j();
            if (!z && this.s0) {
                this.s0 = false;
            }
            float fJ2 = j();
            invalidateSelf();
            if (fJ != fJ2) {
                o();
            }
        }
    }

    public final void r(Drawable drawable) {
        if (this.T != drawable) {
            float fJ = j();
            this.T = drawable;
            float fJ2 = j();
            N(this.T);
            h(this.T);
            invalidateSelf();
            if (fJ != fJ2) {
                o();
            }
        }
    }

    public final void s(ColorStateList colorStateList) {
        Drawable drawable;
        if (this.U != colorStateList) {
            this.U = colorStateList;
            if (this.S && (drawable = this.T) != null && this.R) {
                DrawableCompat.setTintList(drawable, colorStateList);
            }
            onStateChange(getState());
        }
    }

    @Override // android.graphics.drawable.Drawable.Callback
    public final void scheduleDrawable(Drawable drawable, Runnable runnable, long j) {
        Drawable.Callback callback = getCallback();
        if (callback != null) {
            callback.scheduleDrawable(this, runnable, j);
        }
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void setAlpha(int i) {
        if (this.u0 != i) {
            this.u0 = i;
            invalidateSelf();
        }
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void setColorFilter(ColorFilter colorFilter) {
        if (this.v0 != colorFilter) {
            this.v0 = colorFilter;
            invalidateSelf();
        }
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void setTintList(ColorStateList colorStateList) {
        if (this.x0 != colorStateList) {
            this.x0 = colorStateList;
            onStateChange(getState());
        }
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable, android.graphics.drawable.Drawable
    public final void setTintMode(PorterDuff.Mode mode) {
        if (this.y0 != mode) {
            this.y0 = mode;
            ColorStateList colorStateList = this.x0;
            this.w0 = (colorStateList == null || mode == null) ? null : new PorterDuffColorFilter(colorStateList.getColorForState(getState(), 0), mode);
            invalidateSelf();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean setVisible(boolean z, boolean z2) {
        boolean visible = super.setVisible(z, z2);
        if (L()) {
            visible |= this.H.setVisible(z, z2);
        }
        if (K()) {
            visible |= this.T.setVisible(z, z2);
        }
        if (M()) {
            visible |= this.M.setVisible(z, z2);
        }
        if (visible) {
            invalidateSelf();
        }
        return visible;
    }

    public final void t(boolean z) {
        if (this.S != z) {
            boolean zK = K();
            this.S = z;
            boolean zK2 = K();
            if (zK != zK2) {
                Drawable drawable = this.T;
                if (zK2) {
                    h(drawable);
                } else {
                    N(drawable);
                }
                invalidateSelf();
                o();
            }
        }
    }

    public final void u(float f) {
        if (this.B != f) {
            this.B = f;
            setShapeAppearanceModel(getShapeAppearanceModel().withCornerSize(f));
        }
    }

    @Override // android.graphics.drawable.Drawable.Callback
    public final void unscheduleDrawable(Drawable drawable, Runnable runnable) {
        Drawable.Callback callback = getCallback();
        if (callback != null) {
            callback.unscheduleDrawable(this, runnable);
        }
    }

    public final void v(Drawable drawable) {
        Drawable drawable2 = this.H;
        Drawable drawableUnwrap = drawable2 != null ? DrawableCompat.unwrap(drawable2) : null;
        if (drawableUnwrap != drawable) {
            float fJ = j();
            this.H = drawable != null ? DrawableCompat.wrap(drawable).mutate() : null;
            float fJ2 = j();
            N(drawableUnwrap);
            if (L()) {
                h(this.H);
            }
            invalidateSelf();
            if (fJ != fJ2) {
                o();
            }
        }
    }

    public final void w(float f) {
        if (this.J != f) {
            float fJ = j();
            this.J = f;
            float fJ2 = j();
            invalidateSelf();
            if (fJ != fJ2) {
                o();
            }
        }
    }

    public final void x(ColorStateList colorStateList) {
        this.K = true;
        if (this.I != colorStateList) {
            this.I = colorStateList;
            if (L()) {
                DrawableCompat.setTintList(this.H, colorStateList);
            }
            onStateChange(getState());
        }
    }

    public final void y(boolean z) {
        if (this.G != z) {
            boolean zL = L();
            this.G = z;
            boolean zL2 = L();
            if (zL != zL2) {
                Drawable drawable = this.H;
                if (zL2) {
                    h(drawable);
                } else {
                    N(drawable);
                }
                invalidateSelf();
                o();
            }
        }
    }

    public final void z(ColorStateList colorStateList) {
        if (this.C != colorStateList) {
            this.C = colorStateList;
            if (this.G0) {
                setStrokeColor(colorStateList);
            }
            onStateChange(getState());
        }
    }
}
