package defpackage;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Build;
import android.util.AttributeSet;
import android.util.Log;
import android.view.View;
import android.view.accessibility.AccessibilityEvent;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.Checkable;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.cardview.widget.CardView;
import androidx.core.graphics.drawable.DrawableCompat;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class bx0 extends CardView implements Checkable, au1 {
    public static final int CHECKED_ICON_GRAVITY_BOTTOM_END = 8388693;
    public static final int CHECKED_ICON_GRAVITY_BOTTOM_START = 8388691;
    public static final int CHECKED_ICON_GRAVITY_TOP_END = 8388661;
    public static final int CHECKED_ICON_GRAVITY_TOP_START = 8388659;
    public static final int[] e = {R.attr.state_checkable};
    public static final int[] f = {R.attr.state_checked};
    public static final int[] g = {nf1.state_dragged};
    public static final int h = uh1.Widget_MaterialComponents_CardView;
    public final dx0 a;
    public final boolean b;
    public boolean c;
    public boolean d;

    /* JADX WARN: Illegal instructions before constructor call */
    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    public bx0(Context context, AttributeSet attributeSet, int i) {
        Drawable drawable;
        int i2 = h;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.c = false;
        this.d = false;
        this.b = true;
        TypedArray typedArrayD = y12.d(getContext(), attributeSet, di1.MaterialCardView, i, i2, new int[0]);
        dx0 dx0Var = new dx0(this, attributeSet, i);
        this.a = dx0Var;
        ColorStateList cardBackgroundColor = super.getCardBackgroundColor();
        MaterialShapeDrawable materialShapeDrawable = dx0Var.c;
        materialShapeDrawable.setFillColor(cardBackgroundColor);
        dx0Var.b.set(super.getContentPaddingLeft(), super.getContentPaddingTop(), super.getContentPaddingRight(), super.getContentPaddingBottom());
        dx0Var.l();
        bx0 bx0Var = dx0Var.a;
        ColorStateList colorStateListB = nx0.b(bx0Var.getContext(), typedArrayD, di1.MaterialCardView_strokeColor);
        dx0Var.n = colorStateListB;
        if (colorStateListB == null) {
            dx0Var.n = ColorStateList.valueOf(-1);
        }
        dx0Var.h = typedArrayD.getDimensionPixelSize(di1.MaterialCardView_strokeWidth, 0);
        boolean z = typedArrayD.getBoolean(di1.MaterialCardView_android_checkable, false);
        dx0Var.t = z;
        bx0Var.setLongClickable(z);
        dx0Var.l = nx0.b(bx0Var.getContext(), typedArrayD, di1.MaterialCardView_checkedIconTint);
        dx0Var.g(nx0.d(bx0Var.getContext(), typedArrayD, di1.MaterialCardView_checkedIcon));
        dx0Var.f = typedArrayD.getDimensionPixelSize(di1.MaterialCardView_checkedIconSize, 0);
        dx0Var.e = typedArrayD.getDimensionPixelSize(di1.MaterialCardView_checkedIconMargin, 0);
        dx0Var.g = typedArrayD.getInteger(di1.MaterialCardView_checkedIconGravity, 8388661);
        ColorStateList colorStateListB2 = nx0.b(bx0Var.getContext(), typedArrayD, di1.MaterialCardView_rippleColor);
        dx0Var.k = colorStateListB2;
        if (colorStateListB2 == null) {
            dx0Var.k = ColorStateList.valueOf(ix0.b(nf1.colorControlHighlight, bx0Var));
        }
        ColorStateList colorStateListB3 = nx0.b(bx0Var.getContext(), typedArrayD, di1.MaterialCardView_cardForegroundColor);
        colorStateListB3 = colorStateListB3 == null ? ColorStateList.valueOf(0) : colorStateListB3;
        MaterialShapeDrawable materialShapeDrawable2 = dx0Var.d;
        materialShapeDrawable2.setFillColor(colorStateListB3);
        if (!bm1.USE_FRAMEWORK_RIPPLE || (drawable = dx0Var.o) == null) {
            MaterialShapeDrawable materialShapeDrawable3 = dx0Var.q;
            if (materialShapeDrawable3 != null) {
                materialShapeDrawable3.setFillColor(dx0Var.k);
            }
        } else {
            ((RippleDrawable) drawable).setColor(dx0Var.k);
        }
        materialShapeDrawable.setElevation(bx0Var.getCardElevation());
        materialShapeDrawable2.setStroke(dx0Var.h, dx0Var.n);
        bx0Var.setBackgroundInternal(dx0Var.d(materialShapeDrawable));
        Drawable drawableC = dx0Var.j() ? dx0Var.c() : materialShapeDrawable2;
        dx0Var.i = drawableC;
        bx0Var.setForeground(dx0Var.d(drawableC));
        typedArrayD.recycle();
    }

    private RectF getBoundsAsRectF() {
        RectF rectF = new RectF();
        rectF.set(this.a.c.getBounds());
        return rectF;
    }

    public final void e() {
        dx0 dx0Var;
        Drawable drawable;
        if (Build.VERSION.SDK_INT <= 26 || (drawable = (dx0Var = this.a).o) == null) {
            return;
        }
        Rect bounds = drawable.getBounds();
        int i = bounds.bottom;
        dx0Var.o.setBounds(bounds.left, bounds.top, bounds.right, i - 1);
        dx0Var.o.setBounds(bounds.left, bounds.top, bounds.right, i);
    }

    @Override // androidx.cardview.widget.CardView
    public ColorStateList getCardBackgroundColor() {
        return this.a.c.getFillColor();
    }

    public ColorStateList getCardForegroundColor() {
        return this.a.d.getFillColor();
    }

    public float getCardViewRadius() {
        return super.getRadius();
    }

    public Drawable getCheckedIcon() {
        return this.a.j;
    }

    public int getCheckedIconGravity() {
        return this.a.g;
    }

    public int getCheckedIconMargin() {
        return this.a.e;
    }

    public int getCheckedIconSize() {
        return this.a.f;
    }

    public ColorStateList getCheckedIconTint() {
        return this.a.l;
    }

    @Override // androidx.cardview.widget.CardView
    public int getContentPaddingBottom() {
        return this.a.b.bottom;
    }

    @Override // androidx.cardview.widget.CardView
    public int getContentPaddingLeft() {
        return this.a.b.left;
    }

    @Override // androidx.cardview.widget.CardView
    public int getContentPaddingRight() {
        return this.a.b.right;
    }

    @Override // androidx.cardview.widget.CardView
    public int getContentPaddingTop() {
        return this.a.b.top;
    }

    public float getProgress() {
        return this.a.c.getInterpolation();
    }

    @Override // androidx.cardview.widget.CardView
    public float getRadius() {
        return this.a.c.getTopLeftCornerResolvedSize();
    }

    public ColorStateList getRippleColor() {
        return this.a.k;
    }

    public ShapeAppearanceModel getShapeAppearanceModel() {
        return this.a.m;
    }

    @Deprecated
    public int getStrokeColor() {
        ColorStateList colorStateList = this.a.n;
        if (colorStateList == null) {
            return -1;
        }
        return colorStateList.getDefaultColor();
    }

    public ColorStateList getStrokeColorStateList() {
        return this.a.n;
    }

    public int getStrokeWidth() {
        return this.a.h;
    }

    @Override // android.widget.Checkable
    public final boolean isChecked() {
        return this.c;
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        dx0 dx0Var = this.a;
        dx0Var.k();
        e03.x(this, dx0Var.c);
    }

    @Override // android.view.ViewGroup, android.view.View
    public final int[] onCreateDrawableState(int i) {
        int[] iArrOnCreateDrawableState = super.onCreateDrawableState(i + 3);
        dx0 dx0Var = this.a;
        if (dx0Var != null && dx0Var.t) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, e);
        }
        if (this.c) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, f);
        }
        if (this.d) {
            View.mergeDrawableStates(iArrOnCreateDrawableState, g);
        }
        return iArrOnCreateDrawableState;
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityEvent(AccessibilityEvent accessibilityEvent) {
        super.onInitializeAccessibilityEvent(accessibilityEvent);
        accessibilityEvent.setClassName("androidx.cardview.widget.CardView");
        accessibilityEvent.setChecked(this.c);
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        accessibilityNodeInfo.setClassName("androidx.cardview.widget.CardView");
        dx0 dx0Var = this.a;
        accessibilityNodeInfo.setCheckable(dx0Var != null && dx0Var.t);
        accessibilityNodeInfo.setClickable(isClickable());
        accessibilityNodeInfo.setChecked(this.c);
    }

    @Override // androidx.cardview.widget.CardView, android.widget.FrameLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        super.onMeasure(i, i2);
        this.a.e(getMeasuredWidth(), getMeasuredHeight());
    }

    public void setAncestorContentPadding(int i, int i2, int i3, int i4) {
        super.setContentPadding(i, i2, i3, i4);
    }

    @Override // android.view.View
    public void setBackground(Drawable drawable) {
        setBackgroundDrawable(drawable);
    }

    @Override // android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        if (this.b) {
            dx0 dx0Var = this.a;
            if (!dx0Var.s) {
                Log.i("MaterialCardView", "Setting a custom background is not supported.");
                dx0Var.s = true;
            }
            super.setBackgroundDrawable(drawable);
        }
    }

    public void setBackgroundInternal(Drawable drawable) {
        super.setBackgroundDrawable(drawable);
    }

    @Override // androidx.cardview.widget.CardView
    public void setCardBackgroundColor(int i) {
        this.a.c.setFillColor(ColorStateList.valueOf(i));
    }

    @Override // androidx.cardview.widget.CardView
    public void setCardElevation(float f2) {
        super.setCardElevation(f2);
        dx0 dx0Var = this.a;
        dx0Var.c.setElevation(dx0Var.a.getCardElevation());
    }

    public void setCardForegroundColor(ColorStateList colorStateList) {
        MaterialShapeDrawable materialShapeDrawable = this.a.d;
        if (colorStateList == null) {
            colorStateList = ColorStateList.valueOf(0);
        }
        materialShapeDrawable.setFillColor(colorStateList);
    }

    public void setCheckable(boolean z) {
        this.a.t = z;
    }

    @Override // android.widget.Checkable
    public void setChecked(boolean z) {
        if (this.c != z) {
            toggle();
        }
    }

    public void setCheckedIcon(Drawable drawable) {
        this.a.g(drawable);
    }

    public void setCheckedIconGravity(int i) {
        dx0 dx0Var = this.a;
        if (dx0Var.g != i) {
            dx0Var.g = i;
            bx0 bx0Var = dx0Var.a;
            dx0Var.e(bx0Var.getMeasuredWidth(), bx0Var.getMeasuredHeight());
        }
    }

    public void setCheckedIconMargin(int i) {
        this.a.e = i;
    }

    public void setCheckedIconMarginResource(int i) {
        if (i != -1) {
            this.a.e = getResources().getDimensionPixelSize(i);
        }
    }

    public void setCheckedIconResource(int i) {
        this.a.g(AppCompatResources.getDrawable(getContext(), i));
    }

    public void setCheckedIconSize(int i) {
        this.a.f = i;
    }

    public void setCheckedIconSizeResource(int i) {
        if (i != 0) {
            this.a.f = getResources().getDimensionPixelSize(i);
        }
    }

    public void setCheckedIconTint(ColorStateList colorStateList) {
        dx0 dx0Var = this.a;
        dx0Var.l = colorStateList;
        Drawable drawable = dx0Var.j;
        if (drawable != null) {
            DrawableCompat.setTintList(drawable, colorStateList);
        }
    }

    @Override // android.view.View
    public void setClickable(boolean z) {
        super.setClickable(z);
        dx0 dx0Var = this.a;
        if (dx0Var != null) {
            dx0Var.k();
        }
    }

    @Override // androidx.cardview.widget.CardView
    public void setContentPadding(int i, int i2, int i3, int i4) {
        dx0 dx0Var = this.a;
        dx0Var.b.set(i, i2, i3, i4);
        dx0Var.l();
    }

    public void setDragged(boolean z) {
        if (this.d != z) {
            this.d = z;
            refreshDrawableState();
            e();
            invalidate();
        }
    }

    @Override // androidx.cardview.widget.CardView
    public void setMaxCardElevation(float f2) {
        super.setMaxCardElevation(f2);
        this.a.m();
    }

    @Override // androidx.cardview.widget.CardView
    public void setPreventCornerOverlap(boolean z) {
        super.setPreventCornerOverlap(z);
        dx0 dx0Var = this.a;
        dx0Var.m();
        dx0Var.l();
    }

    public void setProgress(float f2) {
        dx0 dx0Var = this.a;
        dx0Var.c.setInterpolation(f2);
        MaterialShapeDrawable materialShapeDrawable = dx0Var.d;
        if (materialShapeDrawable != null) {
            materialShapeDrawable.setInterpolation(f2);
        }
        MaterialShapeDrawable materialShapeDrawable2 = dx0Var.r;
        if (materialShapeDrawable2 != null) {
            materialShapeDrawable2.setInterpolation(f2);
        }
    }

    @Override // androidx.cardview.widget.CardView
    public void setRadius(float f2) {
        super.setRadius(f2);
        dx0 dx0Var = this.a;
        dx0Var.h(dx0Var.m.withCornerSize(f2));
        dx0Var.i.invalidateSelf();
        if (dx0Var.i() || (dx0Var.a.getPreventCornerOverlap() && !dx0Var.c.isRoundRect())) {
            dx0Var.l();
        }
        if (dx0Var.i()) {
            dx0Var.m();
        }
    }

    public void setRippleColor(ColorStateList colorStateList) {
        Drawable drawable;
        dx0 dx0Var = this.a;
        dx0Var.k = colorStateList;
        if (bm1.USE_FRAMEWORK_RIPPLE && (drawable = dx0Var.o) != null) {
            ((RippleDrawable) drawable).setColor(colorStateList);
            return;
        }
        MaterialShapeDrawable materialShapeDrawable = dx0Var.q;
        if (materialShapeDrawable != null) {
            materialShapeDrawable.setFillColor(colorStateList);
        }
    }

    public void setRippleColorResource(int i) {
        Drawable drawable;
        ColorStateList colorStateList = AppCompatResources.getColorStateList(getContext(), i);
        dx0 dx0Var = this.a;
        dx0Var.k = colorStateList;
        if (bm1.USE_FRAMEWORK_RIPPLE && (drawable = dx0Var.o) != null) {
            ((RippleDrawable) drawable).setColor(colorStateList);
            return;
        }
        MaterialShapeDrawable materialShapeDrawable = dx0Var.q;
        if (materialShapeDrawable != null) {
            materialShapeDrawable.setFillColor(colorStateList);
        }
    }

    @Override // defpackage.au1
    public void setShapeAppearanceModel(ShapeAppearanceModel shapeAppearanceModel) {
        setClipToOutline(shapeAppearanceModel.isRoundRect(getBoundsAsRectF()));
        this.a.h(shapeAppearanceModel);
    }

    public void setStrokeColor(ColorStateList colorStateList) {
        dx0 dx0Var = this.a;
        if (dx0Var.n != colorStateList) {
            dx0Var.n = colorStateList;
            dx0Var.d.setStroke(dx0Var.h, colorStateList);
        }
        invalidate();
    }

    public void setStrokeWidth(int i) {
        dx0 dx0Var = this.a;
        if (i != dx0Var.h) {
            dx0Var.h = i;
            dx0Var.d.setStroke(i, dx0Var.n);
        }
        invalidate();
    }

    @Override // androidx.cardview.widget.CardView
    public void setUseCompatPadding(boolean z) {
        super.setUseCompatPadding(z);
        dx0 dx0Var = this.a;
        dx0Var.m();
        dx0Var.l();
    }

    @Override // android.widget.Checkable
    public final void toggle() {
        dx0 dx0Var = this.a;
        if (dx0Var != null && dx0Var.t && isEnabled()) {
            this.c = !this.c;
            refreshDrawableState();
            e();
            dx0Var.f(this.c, true);
        }
    }

    @Override // androidx.cardview.widget.CardView
    public void setCardBackgroundColor(ColorStateList colorStateList) {
        this.a.c.setFillColor(colorStateList);
    }

    public void setStrokeColor(int i) {
        setStrokeColor(ColorStateList.valueOf(i));
    }

    public void setOnCheckedChangeListener(ax0 ax0Var) {
    }

    public bx0(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.materialCardViewStyle);
    }
}
