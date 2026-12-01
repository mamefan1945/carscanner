package androidx.cardview.widget;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.Color;
import android.graphics.Rect;
import android.util.AttributeSet;
import android.view.View;
import android.widget.FrameLayout;
import defpackage.bk;
import defpackage.ck;
import defpackage.dk;
import defpackage.fi1;
import defpackage.if1;
import defpackage.qf;
import defpackage.rf1;
import defpackage.sh1;
import defpackage.vm1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CardView extends FrameLayout {
    private static final int[] COLOR_BACKGROUND_ATTR = {R.attr.colorBackground};
    private static final dk IMPL = new bk();
    private final ck mCardViewDelegate;
    private boolean mCompatPadding;
    final Rect mContentPadding;
    private boolean mPreventCornerOverlap;
    final Rect mShadowBounds;
    int mUserSetMinHeight;
    int mUserSetMinWidth;

    public CardView(Context context, AttributeSet attributeSet, int i) {
        ColorStateList colorStateListValueOf;
        super(context, attributeSet, i);
        Rect rect = new Rect();
        this.mContentPadding = rect;
        this.mShadowBounds = new Rect();
        a aVar = new a(this);
        this.mCardViewDelegate = aVar;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, fi1.CardView, i, sh1.CardView);
        int i2 = fi1.CardView_cardBackgroundColor;
        if (typedArrayObtainStyledAttributes.hasValue(i2)) {
            colorStateListValueOf = typedArrayObtainStyledAttributes.getColorStateList(i2);
        } else {
            TypedArray typedArrayObtainStyledAttributes2 = getContext().obtainStyledAttributes(COLOR_BACKGROUND_ATTR);
            int color = typedArrayObtainStyledAttributes2.getColor(0, 0);
            typedArrayObtainStyledAttributes2.recycle();
            float[] fArr = new float[3];
            Color.colorToHSV(color, fArr);
            colorStateListValueOf = ColorStateList.valueOf(fArr[2] > 0.5f ? getResources().getColor(rf1.cardview_light_background) : getResources().getColor(rf1.cardview_dark_background));
        }
        float dimension = typedArrayObtainStyledAttributes.getDimension(fi1.CardView_cardCornerRadius, qf.HUE_RED);
        float dimension2 = typedArrayObtainStyledAttributes.getDimension(fi1.CardView_cardElevation, qf.HUE_RED);
        float dimension3 = typedArrayObtainStyledAttributes.getDimension(fi1.CardView_cardMaxElevation, qf.HUE_RED);
        this.mCompatPadding = typedArrayObtainStyledAttributes.getBoolean(fi1.CardView_cardUseCompatPadding, false);
        this.mPreventCornerOverlap = typedArrayObtainStyledAttributes.getBoolean(fi1.CardView_cardPreventCornerOverlap, true);
        int dimensionPixelSize = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_contentPadding, 0);
        rect.left = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_contentPaddingLeft, dimensionPixelSize);
        rect.top = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_contentPaddingTop, dimensionPixelSize);
        rect.right = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_contentPaddingRight, dimensionPixelSize);
        rect.bottom = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_contentPaddingBottom, dimensionPixelSize);
        dimension3 = dimension2 > dimension3 ? dimension2 : dimension3;
        this.mUserSetMinWidth = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_android_minWidth, 0);
        this.mUserSetMinHeight = typedArrayObtainStyledAttributes.getDimensionPixelSize(fi1.CardView_android_minHeight, 0);
        typedArrayObtainStyledAttributes.recycle();
        bk bkVar = (bk) IMPL;
        bkVar.getClass();
        vm1 vm1Var = new vm1(dimension, colorStateListValueOf);
        aVar.a = vm1Var;
        setBackgroundDrawable(vm1Var);
        setClipToOutline(true);
        setElevation(dimension2);
        bkVar.a(aVar, dimension3);
    }

    public ColorStateList getCardBackgroundColor() {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        return ((a) ckVar).a.h;
    }

    public float getCardElevation() {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        return ((a) ckVar).b.getElevation();
    }

    public int getContentPaddingBottom() {
        return this.mContentPadding.bottom;
    }

    public int getContentPaddingLeft() {
        return this.mContentPadding.left;
    }

    public int getContentPaddingRight() {
        return this.mContentPadding.right;
    }

    public int getContentPaddingTop() {
        return this.mContentPadding.top;
    }

    public float getMaxCardElevation() {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        return ((a) ckVar).a.e;
    }

    public boolean getPreventCornerOverlap() {
        return this.mPreventCornerOverlap;
    }

    public float getRadius() {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        return ((a) ckVar).a.a;
    }

    public boolean getUseCompatPadding() {
        return this.mCompatPadding;
    }

    @Override // android.widget.FrameLayout, android.view.View
    public void onMeasure(int i, int i2) {
        dk dkVar = IMPL;
        if (dkVar instanceof bk) {
            super.onMeasure(i, i2);
            return;
        }
        int mode = View.MeasureSpec.getMode(i);
        if (mode == Integer.MIN_VALUE || mode == 1073741824) {
            ck ckVar = this.mCardViewDelegate;
            ((bk) dkVar).getClass();
            i = View.MeasureSpec.makeMeasureSpec(Math.max((int) Math.ceil(((a) ckVar).a.a * 2.0f), View.MeasureSpec.getSize(i)), mode);
        }
        int mode2 = View.MeasureSpec.getMode(i2);
        if (mode2 == Integer.MIN_VALUE || mode2 == 1073741824) {
            ck ckVar2 = this.mCardViewDelegate;
            ((bk) dkVar).getClass();
            i2 = View.MeasureSpec.makeMeasureSpec(Math.max((int) Math.ceil(((a) ckVar2).a.a * 2.0f), View.MeasureSpec.getSize(i2)), mode2);
        }
        super.onMeasure(i, i2);
    }

    public void setCardBackgroundColor(int i) {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ColorStateList colorStateListValueOf = ColorStateList.valueOf(i);
        ((bk) dkVar).getClass();
        vm1 vm1Var = ((a) ckVar).a;
        if (colorStateListValueOf == null) {
            vm1Var.getClass();
            colorStateListValueOf = ColorStateList.valueOf(0);
        }
        vm1Var.h = colorStateListValueOf;
        vm1Var.b.setColor(colorStateListValueOf.getColorForState(vm1Var.getState(), vm1Var.h.getDefaultColor()));
        vm1Var.invalidateSelf();
    }

    public void setCardElevation(float f) {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        ((a) ckVar).b.setElevation(f);
    }

    public void setContentPadding(int i, int i2, int i3, int i4) {
        this.mContentPadding.set(i, i2, i3, i4);
        ((bk) IMPL).b(this.mCardViewDelegate);
    }

    public void setMaxCardElevation(float f) {
        ((bk) IMPL).a(this.mCardViewDelegate, f);
    }

    @Override // android.view.View
    public void setMinimumHeight(int i) {
        this.mUserSetMinHeight = i;
        super.setMinimumHeight(i);
    }

    @Override // android.view.View
    public void setMinimumWidth(int i) {
        this.mUserSetMinWidth = i;
        super.setMinimumWidth(i);
    }

    public void setPreventCornerOverlap(boolean z) {
        if (z != this.mPreventCornerOverlap) {
            this.mPreventCornerOverlap = z;
            dk dkVar = IMPL;
            ck ckVar = this.mCardViewDelegate;
            bk bkVar = (bk) dkVar;
            bkVar.getClass();
            bkVar.a(ckVar, ((a) ckVar).a.e);
        }
    }

    public void setRadius(float f) {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        vm1 vm1Var = ((a) ckVar).a;
        if (f == vm1Var.a) {
            return;
        }
        vm1Var.a = f;
        vm1Var.b(null);
        vm1Var.invalidateSelf();
    }

    public void setUseCompatPadding(boolean z) {
        if (this.mCompatPadding != z) {
            this.mCompatPadding = z;
            dk dkVar = IMPL;
            ck ckVar = this.mCardViewDelegate;
            bk bkVar = (bk) dkVar;
            bkVar.getClass();
            bkVar.a(ckVar, ((a) ckVar).a.e);
        }
    }

    public void setCardBackgroundColor(ColorStateList colorStateList) {
        dk dkVar = IMPL;
        ck ckVar = this.mCardViewDelegate;
        ((bk) dkVar).getClass();
        vm1 vm1Var = ((a) ckVar).a;
        if (colorStateList == null) {
            vm1Var.getClass();
            colorStateList = ColorStateList.valueOf(0);
        }
        vm1Var.h = colorStateList;
        vm1Var.b.setColor(colorStateList.getColorForState(vm1Var.getState(), vm1Var.h.getDefaultColor()));
        vm1Var.invalidateSelf();
    }

    @Override // android.view.View
    public void setPadding(int i, int i2, int i3, int i4) {
    }

    @Override // android.view.View
    public void setPaddingRelative(int i, int i2, int i3, int i4) {
    }

    public CardView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, if1.cardViewStyle);
    }

    public CardView(Context context) {
        this(context, null);
    }
}
