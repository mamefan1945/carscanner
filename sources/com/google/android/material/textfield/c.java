package com.google.android.material.textfield;

import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.text.TextUtils;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import androidx.appcompat.widget.AppCompatTextView;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.core.widget.TextViewCompat;
import com.google.android.material.internal.CheckableImageButton;
import defpackage.a32;
import defpackage.ag1;
import defpackage.di1;
import defpackage.hh1;
import defpackage.jj1;
import defpackage.nx0;
import defpackage.pg1;
import defpackage.vd2;
import defpackage.vo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends LinearLayout {
    public final TextInputLayout a;
    public final AppCompatTextView b;
    public CharSequence c;
    public final CheckableImageButton d;
    public ColorStateList e;
    public PorterDuff.Mode f;
    public int g;
    public ImageView.ScaleType h;
    public View.OnLongClickListener i;
    public boolean j;

    public c(TextInputLayout textInputLayout, a32 a32Var) {
        super(textInputLayout.getContext());
        this.a = textInputLayout;
        setVisibility(8);
        setOrientation(0);
        setLayoutParams(new FrameLayout.LayoutParams(-2, -1, 8388611));
        CheckableImageButton checkableImageButton = (CheckableImageButton) LayoutInflater.from(getContext()).inflate(hh1.design_text_input_start_icon, (ViewGroup) this, false);
        this.d = checkableImageButton;
        AppCompatTextView appCompatTextView = new AppCompatTextView(getContext());
        this.b = appCompatTextView;
        if (nx0.e(getContext())) {
            ((ViewGroup.MarginLayoutParams) checkableImageButton.getLayoutParams()).setMarginEnd(0);
        }
        setStartIconOnClickListener(null);
        setStartIconOnLongClickListener(null);
        int i = di1.TextInputLayout_startIconTint;
        TypedArray typedArray = a32Var.b;
        if (typedArray.hasValue(i)) {
            this.e = nx0.a(getContext(), a32Var, i);
        }
        int i2 = di1.TextInputLayout_startIconTintMode;
        if (typedArray.hasValue(i2)) {
            this.f = vd2.g(typedArray.getInt(i2, -1), null);
        }
        int i3 = di1.TextInputLayout_startIconDrawable;
        if (typedArray.hasValue(i3)) {
            setStartIconDrawable(a32Var.b(i3));
            int i4 = di1.TextInputLayout_startIconContentDescription;
            if (typedArray.hasValue(i4)) {
                setStartIconContentDescription(typedArray.getText(i4));
            }
            setStartIconCheckable(typedArray.getBoolean(di1.TextInputLayout_startIconCheckable, true));
        }
        setStartIconMinSize(typedArray.getDimensionPixelSize(di1.TextInputLayout_startIconMinSize, getResources().getDimensionPixelSize(ag1.mtrl_min_touch_target_size)));
        int i5 = di1.TextInputLayout_startIconScaleType;
        if (typedArray.hasValue(i5)) {
            setStartIconScaleType(vo.e(typedArray.getInt(i5, -1)));
        }
        appCompatTextView.setVisibility(8);
        appCompatTextView.setId(pg1.textinput_prefix_text);
        appCompatTextView.setLayoutParams(new LinearLayout.LayoutParams(-2, -2));
        ViewCompat.setAccessibilityLiveRegion(appCompatTextView, 1);
        setPrefixTextAppearance(typedArray.getResourceId(di1.TextInputLayout_prefixTextAppearance, 0));
        int i6 = di1.TextInputLayout_prefixTextColor;
        if (typedArray.hasValue(i6)) {
            setPrefixTextColor(a32Var.a(i6));
        }
        setPrefixText(typedArray.getText(di1.TextInputLayout_prefixText));
        addView(checkableImageButton);
        addView(appCompatTextView);
    }

    public final int a() {
        int marginEnd;
        CheckableImageButton checkableImageButton = this.d;
        if (checkableImageButton.getVisibility() == 0) {
            marginEnd = ((ViewGroup.MarginLayoutParams) checkableImageButton.getLayoutParams()).getMarginEnd() + checkableImageButton.getMeasuredWidth();
        } else {
            marginEnd = 0;
        }
        return ViewCompat.getPaddingStart(this.b) + ViewCompat.getPaddingStart(this) + marginEnd;
    }

    public final void b() {
        EditText editText = this.a.editText;
        if (editText == null) {
            return;
        }
        ViewCompat.setPaddingRelative(this.b, this.d.getVisibility() == 0 ? 0 : ViewCompat.getPaddingStart(editText), editText.getCompoundPaddingTop(), getContext().getResources().getDimensionPixelSize(ag1.material_input_text_to_prefix_suffix_padding), editText.getCompoundPaddingBottom());
    }

    public final void c() {
        int i = (this.c == null || this.j) ? 8 : 0;
        setVisibility((this.d.getVisibility() == 0 || i == 0) ? 0 : 8);
        this.b.setVisibility(i);
        this.a.updateDummyDrawables();
    }

    @Override // android.widget.LinearLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        super.onMeasure(i, i2);
        b();
    }

    public void setPrefixText(CharSequence charSequence) {
        this.c = TextUtils.isEmpty(charSequence) ? null : charSequence;
        this.b.setText(charSequence);
        c();
    }

    public void setPrefixTextAppearance(int i) {
        TextViewCompat.setTextAppearance(this.b, i);
    }

    public void setPrefixTextColor(ColorStateList colorStateList) {
        this.b.setTextColor(colorStateList);
    }

    public void setStartIconCheckable(boolean z) {
        this.d.setCheckable(z);
    }

    public void setStartIconContentDescription(CharSequence charSequence) {
        CheckableImageButton checkableImageButton = this.d;
        if (checkableImageButton.getContentDescription() != charSequence) {
            checkableImageButton.setContentDescription(charSequence);
        }
    }

    public void setStartIconDrawable(Drawable drawable) {
        CheckableImageButton checkableImageButton = this.d;
        checkableImageButton.setImageDrawable(drawable);
        if (drawable == null) {
            setStartIconVisible(false);
            setStartIconOnClickListener(null);
            setStartIconOnLongClickListener(null);
            setStartIconContentDescription(null);
            return;
        }
        ColorStateList colorStateList = this.e;
        PorterDuff.Mode mode = this.f;
        TextInputLayout textInputLayout = this.a;
        vo.a(textInputLayout, checkableImageButton, colorStateList, mode);
        setStartIconVisible(true);
        vo.n(textInputLayout, checkableImageButton, this.e);
    }

    public void setStartIconMinSize(int i) {
        if (i < 0) {
            jj1.h("startIconSize cannot be less than 0");
        } else if (i != this.g) {
            this.g = i;
            CheckableImageButton checkableImageButton = this.d;
            checkableImageButton.setMinimumWidth(i);
            checkableImageButton.setMinimumHeight(i);
        }
    }

    public void setStartIconOnClickListener(View.OnClickListener onClickListener) {
        View.OnLongClickListener onLongClickListener = this.i;
        CheckableImageButton checkableImageButton = this.d;
        checkableImageButton.setOnClickListener(onClickListener);
        vo.o(checkableImageButton, onLongClickListener);
    }

    public void setStartIconOnLongClickListener(View.OnLongClickListener onLongClickListener) {
        this.i = onLongClickListener;
        CheckableImageButton checkableImageButton = this.d;
        checkableImageButton.setOnLongClickListener(onLongClickListener);
        vo.o(checkableImageButton, onLongClickListener);
    }

    public void setStartIconScaleType(ImageView.ScaleType scaleType) {
        this.h = scaleType;
        this.d.setScaleType(scaleType);
    }

    public void setStartIconTintList(ColorStateList colorStateList) {
        if (this.e != colorStateList) {
            this.e = colorStateList;
            vo.a(this.a, this.d, colorStateList, this.f);
        }
    }

    public void setStartIconTintMode(PorterDuff.Mode mode) {
        if (this.f != mode) {
            this.f = mode;
            vo.a(this.a, this.d, this.e, mode);
        }
    }

    public void setStartIconVisible(boolean z) {
        CheckableImageButton checkableImageButton = this.d;
        if ((checkableImageButton.getVisibility() == 0) != z) {
            checkableImageButton.setVisibility(z ? 0 : 8);
            b();
            c();
        }
    }

    public void setupAccessibilityNodeInfo(AccessibilityNodeInfoCompat accessibilityNodeInfoCompat) {
        AppCompatTextView appCompatTextView = this.b;
        if (appCompatTextView.getVisibility() != 0) {
            accessibilityNodeInfoCompat.setTraversalAfter(this.d);
        } else {
            accessibilityNodeInfoCompat.setLabelFor(appCompatTextView);
            accessibilityNodeInfoCompat.setTraversalAfter(appCompatTextView);
        }
    }
}
