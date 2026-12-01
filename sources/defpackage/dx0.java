package defpackage;

import android.R;
import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.graphics.drawable.ColorDrawable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.InsetDrawable;
import android.graphics.drawable.LayerDrawable;
import android.graphics.drawable.RippleDrawable;
import android.graphics.drawable.StateListDrawable;
import android.os.Build;
import android.util.AttributeSet;
import android.view.View;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.ViewCompat;
import com.google.android.material.shape.CornerTreatment;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dx0 {
    public static final ColorDrawable A;
    public static final int DEFAULT_FADE_ANIM_DURATION = 300;
    public static final double z = Math.cos(Math.toRadians(45.0d));
    public final bx0 a;
    public final Rect b;
    public final MaterialShapeDrawable c;
    public final MaterialShapeDrawable d;
    public int e;
    public int f;
    public int g;
    public int h;
    public Drawable i;
    public Drawable j;
    public ColorStateList k;
    public ColorStateList l;
    public ShapeAppearanceModel m;
    public ColorStateList n;
    public Drawable o;
    public LayerDrawable p;
    public MaterialShapeDrawable q;
    public MaterialShapeDrawable r;
    public boolean s;
    public boolean t;
    public ValueAnimator u;
    public final TimeInterpolator v;
    public final int w;
    public final int x;
    public float y;

    static {
        A = Build.VERSION.SDK_INT <= 28 ? new ColorDrawable() : null;
    }

    public dx0(bx0 bx0Var, AttributeSet attributeSet, int i) {
        int i2 = bx0.h;
        this.b = new Rect();
        this.s = false;
        this.y = qf.HUE_RED;
        this.a = bx0Var;
        MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(bx0Var.getContext(), attributeSet, i, i2);
        this.c = materialShapeDrawable;
        materialShapeDrawable.initializeElevationOverlay(bx0Var.getContext());
        materialShapeDrawable.setShadowColor(-12303292);
        ShapeAppearanceModel.Builder builder = materialShapeDrawable.getShapeAppearanceModel().toBuilder();
        TypedArray typedArrayObtainStyledAttributes = bx0Var.getContext().obtainStyledAttributes(attributeSet, di1.CardView, i, uh1.CardView);
        int i3 = di1.CardView_cardCornerRadius;
        if (typedArrayObtainStyledAttributes.hasValue(i3)) {
            builder.setAllCornerSizes(typedArrayObtainStyledAttributes.getDimension(i3, qf.HUE_RED));
        }
        this.d = new MaterialShapeDrawable();
        h(builder.build());
        this.v = b43.v(bx0Var.getContext(), nf1.motionEasingLinearInterpolator, k7.LINEAR_INTERPOLATOR);
        this.w = bw0.c(bx0Var.getContext(), nf1.motionDurationShort2, DEFAULT_FADE_ANIM_DURATION);
        this.x = bw0.c(bx0Var.getContext(), nf1.motionDurationShort1, DEFAULT_FADE_ANIM_DURATION);
        typedArrayObtainStyledAttributes.recycle();
    }

    public static float b(CornerTreatment cornerTreatment, float f) {
        if (cornerTreatment instanceof ym1) {
            return (float) ((1.0d - z) * ((double) f));
        }
        return cornerTreatment instanceof dv ? f / 2.0f : qf.HUE_RED;
    }

    public final float a() {
        CornerTreatment topLeftCorner = this.m.getTopLeftCorner();
        MaterialShapeDrawable materialShapeDrawable = this.c;
        return Math.max(Math.max(b(topLeftCorner, materialShapeDrawable.getTopLeftCornerResolvedSize()), b(this.m.getTopRightCorner(), materialShapeDrawable.getTopRightCornerResolvedSize())), Math.max(b(this.m.getBottomRightCorner(), materialShapeDrawable.getBottomRightCornerResolvedSize()), b(this.m.getBottomLeftCorner(), materialShapeDrawable.getBottomLeftCornerResolvedSize())));
    }

    public final LayerDrawable c() {
        Drawable rippleDrawable;
        if (this.o == null) {
            if (bm1.USE_FRAMEWORK_RIPPLE) {
                this.r = new MaterialShapeDrawable(this.m);
                rippleDrawable = new RippleDrawable(this.k, null, this.r);
            } else {
                StateListDrawable stateListDrawable = new StateListDrawable();
                MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable(this.m);
                this.q = materialShapeDrawable;
                materialShapeDrawable.setFillColor(this.k);
                stateListDrawable.addState(new int[]{R.attr.state_pressed}, this.q);
                rippleDrawable = stateListDrawable;
            }
            this.o = rippleDrawable;
        }
        if (this.p == null) {
            LayerDrawable layerDrawable = new LayerDrawable(new Drawable[]{this.o, this.d, this.j});
            this.p = layerDrawable;
            layerDrawable.setId(2, pg1.mtrl_card_checked_layer_id);
        }
        return this.p;
    }

    public final cx0 d(Drawable drawable) {
        int iCeil;
        int i;
        bx0 bx0Var = this.a;
        if (bx0Var.getUseCompatPadding()) {
            float maxCardElevation = bx0Var.getMaxCardElevation() * 1.5f;
            boolean zI = i();
            float fA = qf.HUE_RED;
            int iCeil2 = (int) Math.ceil(maxCardElevation + (zI ? a() : 0.0f));
            float maxCardElevation2 = bx0Var.getMaxCardElevation();
            if (i()) {
                fA = a();
            }
            iCeil = (int) Math.ceil(maxCardElevation2 + fA);
            i = iCeil2;
        } else {
            iCeil = 0;
            i = 0;
        }
        return new cx0(drawable, iCeil, i, iCeil, i);
    }

    public final void e(int i, int i2) {
        int iCeil;
        int iCeil2;
        int i3;
        int i4;
        if (this.p != null) {
            bx0 bx0Var = this.a;
            if (bx0Var.getUseCompatPadding()) {
                float maxCardElevation = bx0Var.getMaxCardElevation() * 1.5f;
                boolean zI = i();
                float fA = qf.HUE_RED;
                iCeil = (int) Math.ceil((maxCardElevation + (zI ? a() : 0.0f)) * 2.0f);
                float maxCardElevation2 = bx0Var.getMaxCardElevation();
                if (i()) {
                    fA = a();
                }
                iCeil2 = (int) Math.ceil((maxCardElevation2 + fA) * 2.0f);
            } else {
                iCeil = 0;
                iCeil2 = 0;
            }
            int i5 = this.g;
            boolean z2 = (i5 & 8388613) == 8388613;
            int i6 = this.e;
            int i7 = z2 ? ((i - i6) - this.f) - iCeil2 : i6;
            int i8 = (i5 & 80) == 80 ? i6 : ((i2 - i6) - this.f) - iCeil;
            int i9 = (i5 & 8388613) == 8388613 ? i6 : ((i - i6) - this.f) - iCeil2;
            if ((i5 & 80) == 80) {
                i6 = ((i2 - i6) - this.f) - iCeil;
            }
            int i10 = i6;
            if (ViewCompat.getLayoutDirection(bx0Var) == 1) {
                i4 = i9;
                i3 = i7;
            } else {
                i3 = i9;
                i4 = i7;
            }
            this.p.setLayerInset(2, i4, i10, i3, i8);
        }
    }

    public final void f(boolean z2, boolean z3) {
        Drawable drawable = this.j;
        if (drawable != null) {
            float f = qf.HUE_RED;
            if (!z3) {
                drawable.setAlpha(z2 ? p11.ACTION_MASK : 0);
                if (z2) {
                    f = 1.0f;
                }
                this.y = f;
                return;
            }
            if (z2) {
                f = 1.0f;
            }
            float f2 = this.y;
            if (z2) {
                f2 = 1.0f - f2;
            }
            ValueAnimator valueAnimator = this.u;
            if (valueAnimator != null) {
                valueAnimator.cancel();
                this.u = null;
            }
            ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(this.y, f);
            this.u = valueAnimatorOfFloat;
            valueAnimatorOfFloat.addUpdateListener(new b10(this, (byte) 2));
            this.u.setInterpolator(this.v);
            this.u.setDuration((long) ((z2 ? this.w : this.x) * f2));
            this.u.start();
        }
    }

    public final void g(Drawable drawable) {
        if (drawable != null) {
            Drawable drawableMutate = DrawableCompat.wrap(drawable).mutate();
            this.j = drawableMutate;
            DrawableCompat.setTintList(drawableMutate, this.l);
            f(this.a.c, false);
        } else {
            this.j = A;
        }
        LayerDrawable layerDrawable = this.p;
        if (layerDrawable != null) {
            layerDrawable.setDrawableByLayerId(pg1.mtrl_card_checked_layer_id, this.j);
        }
    }

    public final void h(ShapeAppearanceModel shapeAppearanceModel) {
        this.m = shapeAppearanceModel;
        MaterialShapeDrawable materialShapeDrawable = this.c;
        materialShapeDrawable.setShapeAppearanceModel(shapeAppearanceModel);
        materialShapeDrawable.setShadowBitmapDrawingEnable(!materialShapeDrawable.isRoundRect());
        MaterialShapeDrawable materialShapeDrawable2 = this.d;
        if (materialShapeDrawable2 != null) {
            materialShapeDrawable2.setShapeAppearanceModel(shapeAppearanceModel);
        }
        MaterialShapeDrawable materialShapeDrawable3 = this.r;
        if (materialShapeDrawable3 != null) {
            materialShapeDrawable3.setShapeAppearanceModel(shapeAppearanceModel);
        }
        MaterialShapeDrawable materialShapeDrawable4 = this.q;
        if (materialShapeDrawable4 != null) {
            materialShapeDrawable4.setShapeAppearanceModel(shapeAppearanceModel);
        }
    }

    public final boolean i() {
        bx0 bx0Var = this.a;
        return bx0Var.getPreventCornerOverlap() && this.c.isRoundRect() && bx0Var.getUseCompatPadding();
    }

    public final boolean j() {
        View view = this.a;
        if (view.isClickable()) {
            return true;
        }
        while (view.isDuplicateParentStateEnabled() && (view.getParent() instanceof View)) {
            view = (View) view.getParent();
        }
        return view.isClickable();
    }

    public final void k() {
        Drawable drawable = this.i;
        Drawable drawableC = j() ? c() : this.d;
        this.i = drawableC;
        if (drawable != drawableC) {
            bx0 bx0Var = this.a;
            if (bx0Var.getForeground() instanceof InsetDrawable) {
                ((InsetDrawable) bx0Var.getForeground()).setDrawable(drawableC);
            } else {
                bx0Var.setForeground(d(drawableC));
            }
        }
    }

    public final void l() {
        bx0 bx0Var = this.a;
        boolean preventCornerOverlap = bx0Var.getPreventCornerOverlap();
        float cardViewRadius = qf.HUE_RED;
        float fA = ((!preventCornerOverlap || this.c.isRoundRect()) && !i()) ? 0.0f : a();
        if (bx0Var.getPreventCornerOverlap() && bx0Var.getUseCompatPadding()) {
            cardViewRadius = (float) ((1.0d - z) * ((double) bx0Var.getCardViewRadius()));
        }
        int i = (int) (fA - cardViewRadius);
        Rect rect = this.b;
        bx0Var.setAncestorContentPadding(rect.left + i, rect.top + i, rect.right + i, rect.bottom + i);
    }

    public final void m() {
        boolean z2 = this.s;
        bx0 bx0Var = this.a;
        if (!z2) {
            bx0Var.setBackgroundInternal(d(this.c));
        }
        bx0Var.setForeground(d(this.i));
    }
}
