package com.google.android.material.textfield;

import android.content.res.ColorStateList;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.drawable.Drawable;
import android.text.TextUtils;
import android.util.SparseArray;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.accessibility.AccessibilityManager;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageView;
import android.widget.LinearLayout;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.widget.AppCompatTextView;
import androidx.core.view.ViewCompat;
import androidx.core.widget.TextViewCompat;
import com.google.android.material.internal.CheckableImageButton;
import defpackage.a32;
import defpackage.ag1;
import defpackage.b2;
import defpackage.di1;
import defpackage.eu;
import defpackage.hh1;
import defpackage.jj1;
import defpackage.l50;
import defpackage.m50;
import defpackage.mk;
import defpackage.nx0;
import defpackage.o10;
import defpackage.o2;
import defpackage.p0;
import defpackage.p22;
import defpackage.pg1;
import defpackage.qa1;
import defpackage.qh1;
import defpackage.sn;
import defpackage.vd2;
import defpackage.vo;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends LinearLayout {
    public final TextInputLayout a;
    public final FrameLayout b;
    public final CheckableImageButton c;
    public ColorStateList d;
    public PorterDuff.Mode e;
    public View.OnLongClickListener f;
    public final CheckableImageButton g;
    public final l50 h;
    public int i;
    public final LinkedHashSet j;
    public ColorStateList k;
    public PorterDuff.Mode l;
    public int m;
    public ImageView.ScaleType n;
    public View.OnLongClickListener o;
    public CharSequence p;
    public final AppCompatTextView q;
    public boolean r;
    public EditText s;
    public final AccessibilityManager t;
    public o2 u;
    public final p22 v;

    public b(TextInputLayout textInputLayout, a32 a32Var) {
        super(textInputLayout.getContext());
        this.i = 0;
        this.j = new LinkedHashSet();
        this.v = new p22(this, (byte) 2);
        a aVar = new a(this);
        this.t = (AccessibilityManager) getContext().getSystemService("accessibility");
        this.a = textInputLayout;
        setVisibility(8);
        setOrientation(0);
        setLayoutParams(new FrameLayout.LayoutParams(-2, -1, 8388613));
        FrameLayout frameLayout = new FrameLayout(getContext());
        this.b = frameLayout;
        frameLayout.setVisibility(8);
        frameLayout.setLayoutParams(new LinearLayout.LayoutParams(-2, -1));
        LayoutInflater layoutInflaterFrom = LayoutInflater.from(getContext());
        CheckableImageButton checkableImageButtonB = b(this, layoutInflaterFrom, pg1.text_input_error_icon);
        this.c = checkableImageButtonB;
        CheckableImageButton checkableImageButtonB2 = b(frameLayout, layoutInflaterFrom, pg1.text_input_end_icon);
        this.g = checkableImageButtonB2;
        this.h = new l50(this, a32Var);
        AppCompatTextView appCompatTextView = new AppCompatTextView(getContext());
        this.q = appCompatTextView;
        int i = di1.TextInputLayout_errorIconTint;
        TypedArray typedArray = a32Var.b;
        if (typedArray.hasValue(i)) {
            this.d = nx0.a(getContext(), a32Var, i);
        }
        int i2 = di1.TextInputLayout_errorIconTintMode;
        if (typedArray.hasValue(i2)) {
            this.e = vd2.g(typedArray.getInt(i2, -1), null);
        }
        int i3 = di1.TextInputLayout_errorIconDrawable;
        if (typedArray.hasValue(i3)) {
            setErrorIconDrawable(a32Var.b(i3));
        }
        checkableImageButtonB.setContentDescription(getResources().getText(qh1.error_icon_content_description));
        ViewCompat.setImportantForAccessibility(checkableImageButtonB, 2);
        checkableImageButtonB.setClickable(false);
        checkableImageButtonB.setPressable(false);
        checkableImageButtonB.setFocusable(false);
        int i4 = di1.TextInputLayout_passwordToggleEnabled;
        if (!typedArray.hasValue(i4)) {
            int i5 = di1.TextInputLayout_endIconTint;
            if (typedArray.hasValue(i5)) {
                this.k = nx0.a(getContext(), a32Var, i5);
            }
            int i6 = di1.TextInputLayout_endIconTintMode;
            if (typedArray.hasValue(i6)) {
                this.l = vd2.g(typedArray.getInt(i6, -1), null);
            }
        }
        int i7 = di1.TextInputLayout_endIconMode;
        if (typedArray.hasValue(i7)) {
            setEndIconMode(typedArray.getInt(i7, 0));
            int i8 = di1.TextInputLayout_endIconContentDescription;
            if (typedArray.hasValue(i8)) {
                setEndIconContentDescription(typedArray.getText(i8));
            }
            setEndIconCheckable(typedArray.getBoolean(di1.TextInputLayout_endIconCheckable, true));
        } else if (typedArray.hasValue(i4)) {
            int i9 = di1.TextInputLayout_passwordToggleTint;
            if (typedArray.hasValue(i9)) {
                this.k = nx0.a(getContext(), a32Var, i9);
            }
            int i10 = di1.TextInputLayout_passwordToggleTintMode;
            if (typedArray.hasValue(i10)) {
                this.l = vd2.g(typedArray.getInt(i10, -1), null);
            }
            setEndIconMode(typedArray.getBoolean(i4, false) ? 1 : 0);
            setEndIconContentDescription(typedArray.getText(di1.TextInputLayout_passwordToggleContentDescription));
        }
        setEndIconMinSize(typedArray.getDimensionPixelSize(di1.TextInputLayout_endIconMinSize, getResources().getDimensionPixelSize(ag1.mtrl_min_touch_target_size)));
        int i11 = di1.TextInputLayout_endIconScaleType;
        if (typedArray.hasValue(i11)) {
            setEndIconScaleType(vo.e(typedArray.getInt(i11, -1)));
        }
        appCompatTextView.setVisibility(8);
        appCompatTextView.setId(pg1.textinput_suffix_text);
        appCompatTextView.setLayoutParams(new LinearLayout.LayoutParams(-2, -2, 80.0f));
        ViewCompat.setAccessibilityLiveRegion(appCompatTextView, 1);
        setSuffixTextAppearance(typedArray.getResourceId(di1.TextInputLayout_suffixTextAppearance, 0));
        int i12 = di1.TextInputLayout_suffixTextColor;
        if (typedArray.hasValue(i12)) {
            setSuffixTextColor(a32Var.a(i12));
        }
        setSuffixText(typedArray.getText(di1.TextInputLayout_suffixText));
        frameLayout.addView(checkableImageButtonB2);
        addView(appCompatTextView);
        addView(frameLayout);
        addView(checkableImageButtonB);
        textInputLayout.addOnEditTextAttachedListener(aVar);
        addOnAttachStateChangeListener(new mk(this, (byte) 2));
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void setOnFocusChangeListenersIfNeeded(m50 m50Var) {
        if (this.s == null) {
            return;
        }
        if (m50Var.e() != null) {
            this.s.setOnFocusChangeListener(m50Var.e());
        }
        if (m50Var.g() != null) {
            this.g.setOnFocusChangeListener(m50Var.g());
        }
    }

    private void setUpDelegate(m50 m50Var) {
        AccessibilityManager accessibilityManager;
        m50Var.q();
        o2 o2VarH = m50Var.h();
        this.u = o2VarH;
        if (o2VarH == null || (accessibilityManager = this.t) == null || !ViewCompat.isAttachedToWindow(this)) {
            return;
        }
        accessibilityManager.addTouchExplorationStateChangeListener(new p0(this.u));
    }

    public final CheckableImageButton b(ViewGroup viewGroup, LayoutInflater layoutInflater, int i) {
        CheckableImageButton checkableImageButton = (CheckableImageButton) layoutInflater.inflate(hh1.design_text_input_end_icon, viewGroup, false);
        checkableImageButton.setId(i);
        if (nx0.e(getContext())) {
            ((ViewGroup.MarginLayoutParams) checkableImageButton.getLayoutParams()).setMarginStart(0);
        }
        return checkableImageButton;
    }

    public final m50 c() {
        m50 euVar;
        int i = this.i;
        l50 l50Var = this.h;
        SparseArray sparseArray = (SparseArray) l50Var.c;
        m50 m50Var = (m50) sparseArray.get(i);
        if (m50Var != null) {
            return m50Var;
        }
        b bVar = (b) l50Var.d;
        if (i != -1) {
            byte b = 1;
            if (i == 0) {
                euVar = new eu(bVar, b);
            } else if (i == 1) {
                euVar = new qa1(bVar, l50Var.b);
            } else if (i == 2) {
                euVar = new sn(bVar);
            } else {
                if (i != 3) {
                    jj1.h(b2.j(i, "Invalid end icon mode: "));
                    return null;
                }
                euVar = new o10(bVar);
            }
        } else {
            euVar = new eu(bVar, (byte) 0);
        }
        sparseArray.append(i, euVar);
        return euVar;
    }

    public final int d() {
        int marginStart;
        if (e() || f()) {
            CheckableImageButton checkableImageButton = this.g;
            marginStart = ((ViewGroup.MarginLayoutParams) checkableImageButton.getLayoutParams()).getMarginStart() + checkableImageButton.getMeasuredWidth();
        } else {
            marginStart = 0;
        }
        return ViewCompat.getPaddingEnd(this.q) + ViewCompat.getPaddingEnd(this) + marginStart;
    }

    public final boolean e() {
        return this.b.getVisibility() == 0 && this.g.getVisibility() == 0;
    }

    public final boolean f() {
        return this.c.getVisibility() == 0;
    }

    public final void g(boolean z) {
        boolean z2;
        boolean zIsActivated;
        boolean z3;
        m50 m50VarC = c();
        boolean zJ = m50VarC.j();
        CheckableImageButton checkableImageButton = this.g;
        boolean z4 = true;
        if (!zJ || (z3 = checkableImageButton.d) == m50VarC.k()) {
            z2 = false;
        } else {
            checkableImageButton.setChecked(!z3);
            z2 = true;
        }
        if (!(m50VarC instanceof o10) || (zIsActivated = checkableImageButton.isActivated()) == ((o10) m50VarC).l) {
            z4 = z2;
        } else {
            setEndIconActivated(!zIsActivated);
        }
        if (z || z4) {
            vo.n(this.a, checkableImageButton, this.k);
        }
    }

    public final void h() {
        this.b.setVisibility((this.g.getVisibility() != 0 || f()) ? 8 : 0);
        setVisibility((e() || f() || ((this.p == null || this.r) ? '\b' : (char) 0) == 0) ? 0 : 8);
    }

    public final void i() {
        CheckableImageButton checkableImageButton = this.c;
        Drawable drawable = checkableImageButton.getDrawable();
        TextInputLayout textInputLayout = this.a;
        checkableImageButton.setVisibility((drawable != null && textInputLayout.isErrorEnabled() && textInputLayout.shouldShowError()) ? 0 : 8);
        h();
        j();
        if (this.i != 0) {
            return;
        }
        textInputLayout.updateDummyDrawables();
    }

    public final void j() {
        TextInputLayout textInputLayout = this.a;
        if (textInputLayout.editText == null) {
            return;
        }
        ViewCompat.setPaddingRelative(this.q, getContext().getResources().getDimensionPixelSize(ag1.material_input_text_to_prefix_suffix_padding), textInputLayout.editText.getPaddingTop(), (e() || f()) ? 0 : ViewCompat.getPaddingEnd(textInputLayout.editText), textInputLayout.editText.getPaddingBottom());
    }

    public final void k() {
        AppCompatTextView appCompatTextView = this.q;
        int visibility = appCompatTextView.getVisibility();
        int i = (this.p == null || this.r) ? 8 : 0;
        if (visibility != i) {
            c().o(i == 0);
        }
        h();
        appCompatTextView.setVisibility(i);
        this.a.updateDummyDrawables();
    }

    public void setEndIconActivated(boolean z) {
        this.g.setActivated(z);
    }

    public void setEndIconCheckable(boolean z) {
        this.g.setCheckable(z);
    }

    public void setEndIconContentDescription(int i) {
        setEndIconContentDescription(i != 0 ? getResources().getText(i) : null);
    }

    public void setEndIconDrawable(Drawable drawable) {
        CheckableImageButton checkableImageButton = this.g;
        checkableImageButton.setImageDrawable(drawable);
        if (drawable != null) {
            ColorStateList colorStateList = this.k;
            PorterDuff.Mode mode = this.l;
            TextInputLayout textInputLayout = this.a;
            vo.a(textInputLayout, checkableImageButton, colorStateList, mode);
            vo.n(textInputLayout, checkableImageButton, this.k);
        }
    }

    public void setEndIconMinSize(int i) {
        if (i < 0) {
            jj1.h("endIconSize cannot be less than 0");
            return;
        }
        if (i != this.m) {
            this.m = i;
            CheckableImageButton checkableImageButton = this.g;
            checkableImageButton.setMinimumWidth(i);
            checkableImageButton.setMinimumHeight(i);
            CheckableImageButton checkableImageButton2 = this.c;
            checkableImageButton2.setMinimumWidth(i);
            checkableImageButton2.setMinimumHeight(i);
        }
    }

    public void setEndIconMode(int i) {
        TextInputLayout textInputLayout;
        AccessibilityManager accessibilityManager;
        if (this.i == i) {
            return;
        }
        m50 m50VarC = c();
        o2 o2Var = this.u;
        if (o2Var != null && (accessibilityManager = this.t) != null) {
            accessibilityManager.removeTouchExplorationStateChangeListener(new p0(o2Var));
        }
        this.u = null;
        m50VarC.r();
        int i2 = this.i;
        this.i = i;
        Iterator it = this.j.iterator();
        while (true) {
            boolean zHasNext = it.hasNext();
            textInputLayout = this.a;
            if (!zHasNext) {
                break;
            } else {
                ((TextInputLayout.OnEndIconChangedListener) it.next()).onEndIconChanged(textInputLayout, i2);
            }
        }
        setEndIconVisible(i != 0);
        m50 m50VarC2 = c();
        int iD = this.h.a;
        if (iD == 0) {
            iD = m50VarC2.d();
        }
        setEndIconDrawable(iD);
        setEndIconContentDescription(m50VarC2.c());
        setEndIconCheckable(m50VarC2.j());
        if (!m50VarC2.i(textInputLayout.getBoxBackgroundMode())) {
            throw new IllegalStateException("The current box background mode " + textInputLayout.getBoxBackgroundMode() + " is not supported by the end icon mode " + i);
        }
        setUpDelegate(m50VarC2);
        setEndIconOnClickListener(m50VarC2.f());
        EditText editText = this.s;
        if (editText != null) {
            m50VarC2.l(editText);
            setOnFocusChangeListenersIfNeeded(m50VarC2);
        }
        vo.a(textInputLayout, this.g, this.k, this.l);
        g(true);
    }

    public void setEndIconOnClickListener(View.OnClickListener onClickListener) {
        View.OnLongClickListener onLongClickListener = this.o;
        CheckableImageButton checkableImageButton = this.g;
        checkableImageButton.setOnClickListener(onClickListener);
        vo.o(checkableImageButton, onLongClickListener);
    }

    public void setEndIconOnLongClickListener(View.OnLongClickListener onLongClickListener) {
        this.o = onLongClickListener;
        CheckableImageButton checkableImageButton = this.g;
        checkableImageButton.setOnLongClickListener(onLongClickListener);
        vo.o(checkableImageButton, onLongClickListener);
    }

    public void setEndIconScaleType(ImageView.ScaleType scaleType) {
        this.n = scaleType;
        this.g.setScaleType(scaleType);
        this.c.setScaleType(scaleType);
    }

    public void setEndIconTintList(ColorStateList colorStateList) {
        if (this.k != colorStateList) {
            this.k = colorStateList;
            vo.a(this.a, this.g, colorStateList, this.l);
        }
    }

    public void setEndIconTintMode(PorterDuff.Mode mode) {
        if (this.l != mode) {
            this.l = mode;
            vo.a(this.a, this.g, this.k, mode);
        }
    }

    public void setEndIconVisible(boolean z) {
        if (e() != z) {
            this.g.setVisibility(z ? 0 : 8);
            h();
            j();
            this.a.updateDummyDrawables();
        }
    }

    public void setErrorIconDrawable(int i) {
        setErrorIconDrawable(i != 0 ? AppCompatResources.getDrawable(getContext(), i) : null);
        vo.n(this.a, this.c, this.d);
    }

    public void setErrorIconOnClickListener(View.OnClickListener onClickListener) {
        View.OnLongClickListener onLongClickListener = this.f;
        CheckableImageButton checkableImageButton = this.c;
        checkableImageButton.setOnClickListener(onClickListener);
        vo.o(checkableImageButton, onLongClickListener);
    }

    public void setErrorIconOnLongClickListener(View.OnLongClickListener onLongClickListener) {
        this.f = onLongClickListener;
        CheckableImageButton checkableImageButton = this.c;
        checkableImageButton.setOnLongClickListener(onLongClickListener);
        vo.o(checkableImageButton, onLongClickListener);
    }

    public void setErrorIconTintList(ColorStateList colorStateList) {
        if (this.d != colorStateList) {
            this.d = colorStateList;
            vo.a(this.a, this.c, colorStateList, this.e);
        }
    }

    public void setErrorIconTintMode(PorterDuff.Mode mode) {
        if (this.e != mode) {
            this.e = mode;
            vo.a(this.a, this.c, this.d, mode);
        }
    }

    public void setPasswordVisibilityToggleContentDescription(int i) {
        setPasswordVisibilityToggleContentDescription(i != 0 ? getResources().getText(i) : null);
    }

    public void setPasswordVisibilityToggleDrawable(int i) {
        setPasswordVisibilityToggleDrawable(i != 0 ? AppCompatResources.getDrawable(getContext(), i) : null);
    }

    public void setPasswordVisibilityToggleEnabled(boolean z) {
        if (z && this.i != 1) {
            setEndIconMode(1);
        } else {
            if (z) {
                return;
            }
            setEndIconMode(0);
        }
    }

    public void setPasswordVisibilityToggleTintList(ColorStateList colorStateList) {
        this.k = colorStateList;
        vo.a(this.a, this.g, colorStateList, this.l);
    }

    public void setPasswordVisibilityToggleTintMode(PorterDuff.Mode mode) {
        this.l = mode;
        vo.a(this.a, this.g, this.k, mode);
    }

    public void setSuffixText(CharSequence charSequence) {
        this.p = TextUtils.isEmpty(charSequence) ? null : charSequence;
        this.q.setText(charSequence);
        k();
    }

    public void setSuffixTextAppearance(int i) {
        TextViewCompat.setTextAppearance(this.q, i);
    }

    public void setSuffixTextColor(ColorStateList colorStateList) {
        this.q.setTextColor(colorStateList);
    }

    public void setEndIconContentDescription(CharSequence charSequence) {
        CheckableImageButton checkableImageButton = this.g;
        if (checkableImageButton.getContentDescription() != charSequence) {
            checkableImageButton.setContentDescription(charSequence);
        }
    }

    public void setPasswordVisibilityToggleContentDescription(CharSequence charSequence) {
        this.g.setContentDescription(charSequence);
    }

    public void setPasswordVisibilityToggleDrawable(Drawable drawable) {
        this.g.setImageDrawable(drawable);
    }

    public void setEndIconDrawable(int i) {
        setEndIconDrawable(i != 0 ? AppCompatResources.getDrawable(getContext(), i) : null);
    }

    public void setErrorIconDrawable(Drawable drawable) {
        CheckableImageButton checkableImageButton = this.c;
        checkableImageButton.setImageDrawable(drawable);
        i();
        vo.a(this.a, checkableImageButton, this.d, this.e);
    }
}
