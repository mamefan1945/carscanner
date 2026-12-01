package androidx.appcompat.widget;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.PorterDuff;
import android.graphics.Typeface;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.text.InputFilter;
import android.util.AttributeSet;
import android.view.ActionMode;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import android.view.inputmethod.InputMethodManager;
import android.view.textclassifier.TextClassifier;
import android.widget.TextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.core.text.PrecomputedTextCompat;
import androidx.core.widget.TextViewCompat;
import defpackage.c32;
import defpackage.c9;
import defpackage.cd;
import defpackage.ea;
import defpackage.fa;
import defpackage.g72;
import defpackage.ga;
import defpackage.gv0;
import defpackage.ha;
import defpackage.jj1;
import defpackage.ma;
import defpackage.vo;
import defpackage.w9;
import defpackage.wd2;
import defpackage.x22;
import defpackage.x7;
import defpackage.x9;
import defpackage.z12;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.Future;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AppCompatTextView extends TextView implements c32, cd {
    private final x7 mBackgroundTintHelper;
    private c9 mEmojiTextViewHelper;
    private boolean mIsSetTypefaceProcessing;
    private Future<PrecomputedTextCompat> mPrecomputedTextFuture;
    private fa mSuperCaller;
    private final x9 mTextClassifierHelper;
    private final ea mTextHelper;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public AppCompatTextView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        x22.a(context);
        this.mIsSetTypefaceProcessing = false;
        this.mSuperCaller = null;
        z12.a(this, getContext());
        x7 x7Var = new x7(this);
        this.mBackgroundTintHelper = x7Var;
        x7Var.d(attributeSet, i);
        ea eaVar = new ea(this);
        this.mTextHelper = eaVar;
        eaVar.f(attributeSet, i);
        eaVar.b();
        x9 x9Var = new x9();
        x9Var.a = this;
        this.mTextClassifierHelper = x9Var;
        getEmojiTextViewHelper().a(attributeSet, i);
    }

    private c9 getEmojiTextViewHelper() {
        c9 c9Var = this.mEmojiTextViewHelper;
        if (c9Var != null) {
            return c9Var;
        }
        c9 c9Var2 = new c9(this);
        this.mEmojiTextViewHelper = c9Var2;
        return c9Var2;
    }

    @Override // android.widget.TextView, android.view.View
    public void drawableStateChanged() {
        super.drawableStateChanged();
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.a();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeMaxTextSize() {
        if (wd2.c) {
            return super.getAutoSizeMaxTextSize();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return Math.round(eaVar.i.e);
        }
        return -1;
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeMinTextSize() {
        if (wd2.c) {
            return super.getAutoSizeMinTextSize();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return Math.round(eaVar.i.d);
        }
        return -1;
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeStepGranularity() {
        if (wd2.c) {
            return super.getAutoSizeStepGranularity();
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return Math.round(eaVar.i.c);
        }
        return -1;
    }

    @Override // android.widget.TextView, defpackage.cd
    public int[] getAutoSizeTextAvailableSizes() {
        if (wd2.c) {
            return super.getAutoSizeTextAvailableSizes();
        }
        ea eaVar = this.mTextHelper;
        return eaVar != null ? eaVar.i.f : new int[0];
    }

    @Override // android.widget.TextView, defpackage.cd
    public int getAutoSizeTextType() {
        if (wd2.c) {
            return super.getAutoSizeTextType() == 1 ? 1 : 0;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            return eaVar.i.a;
        }
        return 0;
    }

    @Override // android.widget.TextView
    public ActionMode.Callback getCustomSelectionActionModeCallback() {
        return TextViewCompat.unwrapCustomSelectionActionModeCallback(super.getCustomSelectionActionModeCallback());
    }

    @Override // android.widget.TextView
    public int getFirstBaselineToTopHeight() {
        return TextViewCompat.getFirstBaselineToTopHeight(this);
    }

    @Override // android.widget.TextView
    public int getLastBaselineToBottomHeight() {
        return TextViewCompat.getLastBaselineToBottomHeight(this);
    }

    public fa getSuperCaller() {
        fa faVar = this.mSuperCaller;
        if (faVar != null) {
            return faVar;
        }
        int i = Build.VERSION.SDK_INT;
        if (i >= 34) {
            ha haVar = new ha(this);
            this.mSuperCaller = haVar;
            return haVar;
        }
        if (i >= 28) {
            ga gaVar = new ga(this);
            this.mSuperCaller = gaVar;
            return gaVar;
        }
        if (i < 26) {
            return faVar;
        }
        gv0 gv0Var = new gv0((Object) this, (byte) 7);
        this.mSuperCaller = gv0Var;
        return gv0Var;
    }

    public ColorStateList getSupportBackgroundTintList() {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            return x7Var.b();
        }
        return null;
    }

    public PorterDuff.Mode getSupportBackgroundTintMode() {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            return x7Var.c();
        }
        return null;
    }

    @Override // defpackage.c32
    public ColorStateList getSupportCompoundDrawablesTintList() {
        return this.mTextHelper.d();
    }

    @Override // defpackage.c32
    public PorterDuff.Mode getSupportCompoundDrawablesTintMode() {
        return this.mTextHelper.e();
    }

    @Override // android.widget.TextView
    public CharSequence getText() {
        Future<PrecomputedTextCompat> future = this.mPrecomputedTextFuture;
        if (future != null) {
            try {
                this.mPrecomputedTextFuture = null;
                TextViewCompat.setPrecomputedText(this, future.get());
            } catch (InterruptedException | ExecutionException unused) {
            }
        }
        return super.getText();
    }

    @Override // android.widget.TextView
    public TextClassifier getTextClassifier() {
        x9 x9Var;
        if (Build.VERSION.SDK_INT >= 28 || (x9Var = this.mTextClassifierHelper) == null) {
            return super.getTextClassifier();
        }
        TextClassifier textClassifier = x9Var.b;
        return textClassifier == null ? w9.a(x9Var.a) : textClassifier;
    }

    public PrecomputedTextCompat.Params getTextMetricsParamsCompat() {
        return TextViewCompat.getTextMetricsParams(this);
    }

    public boolean isEmojiCompatEnabled() {
        return getEmojiTextViewHelper().b.isEnabled();
    }

    @Override // android.widget.TextView, android.view.View
    public InputConnection onCreateInputConnection(EditorInfo editorInfo) {
        InputConnection inputConnectionOnCreateInputConnection = super.onCreateInputConnection(editorInfo);
        this.mTextHelper.getClass();
        ea.h(editorInfo, inputConnectionOnCreateInputConnection, this);
        vo.l(editorInfo, inputConnectionOnCreateInputConnection, this);
        return inputConnectionOnCreateInputConnection;
    }

    @Override // android.view.View
    public void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        int i = Build.VERSION.SDK_INT;
        if (i < 30 || i >= 33 || !onCheckIsTextEditor()) {
            return;
        }
        ((InputMethodManager) getContext().getSystemService("input_method")).isActive(this);
    }

    @Override // android.widget.TextView, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        ea eaVar = this.mTextHelper;
        if (eaVar == null || wd2.c) {
            return;
        }
        eaVar.i.a();
    }

    @Override // android.widget.TextView, android.view.View
    public void onMeasure(int i, int i2) {
        Future<PrecomputedTextCompat> future = this.mPrecomputedTextFuture;
        if (future != null) {
            try {
                this.mPrecomputedTextFuture = null;
                TextViewCompat.setPrecomputedText(this, future.get());
            } catch (InterruptedException | ExecutionException unused) {
            }
        }
        super.onMeasure(i, i2);
    }

    @Override // android.widget.TextView
    public void onTextChanged(CharSequence charSequence, int i, int i2, int i3) {
        super.onTextChanged(charSequence, i, i2, i3);
        ea eaVar = this.mTextHelper;
        if (eaVar == null || wd2.c || !eaVar.i.f()) {
            return;
        }
        this.mTextHelper.i.a();
    }

    @Override // android.widget.TextView
    public void setAllCaps(boolean z) {
        super.setAllCaps(z);
        getEmojiTextViewHelper().b(z);
    }

    @Override // android.widget.TextView, defpackage.cd
    public void setAutoSizeTextTypeUniformWithConfiguration(int i, int i2, int i3, int i4) {
        if (wd2.c) {
            super.setAutoSizeTextTypeUniformWithConfiguration(i, i2, i3, i4);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.i(i, i2, i3, i4);
        }
    }

    @Override // android.widget.TextView, defpackage.cd
    public void setAutoSizeTextTypeUniformWithPresetSizes(int[] iArr, int i) {
        if (wd2.c) {
            super.setAutoSizeTextTypeUniformWithPresetSizes(iArr, i);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.j(iArr, i);
        }
    }

    @Override // android.widget.TextView, defpackage.cd
    public void setAutoSizeTextTypeWithDefaults(int i) {
        if (wd2.c) {
            super.setAutoSizeTextTypeWithDefaults(i);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.k(i);
        }
    }

    @Override // android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        super.setBackgroundDrawable(drawable);
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.e();
        }
    }

    @Override // android.view.View
    public void setBackgroundResource(int i) {
        super.setBackgroundResource(i);
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.f(i);
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawables(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawables(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelative(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawablesRelative(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelativeWithIntrinsicBounds(int i, int i2, int i3, int i4) {
        Context context = getContext();
        setCompoundDrawablesRelativeWithIntrinsicBounds(i != 0 ? AppCompatResources.getDrawable(context, i) : null, i2 != 0 ? AppCompatResources.getDrawable(context, i2) : null, i3 != 0 ? AppCompatResources.getDrawable(context, i3) : null, i4 != 0 ? AppCompatResources.getDrawable(context, i4) : null);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesWithIntrinsicBounds(int i, int i2, int i3, int i4) {
        Context context = getContext();
        setCompoundDrawablesWithIntrinsicBounds(i != 0 ? AppCompatResources.getDrawable(context, i) : null, i2 != 0 ? AppCompatResources.getDrawable(context, i2) : null, i3 != 0 ? AppCompatResources.getDrawable(context, i3) : null, i4 != 0 ? AppCompatResources.getDrawable(context, i4) : null);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCustomSelectionActionModeCallback(ActionMode.Callback callback) {
        super.setCustomSelectionActionModeCallback(TextViewCompat.wrapCustomSelectionActionModeCallback(this, callback));
    }

    public void setEmojiCompatEnabled(boolean z) {
        getEmojiTextViewHelper().c(z);
    }

    @Override // android.widget.TextView
    public void setFilters(InputFilter[] inputFilterArr) {
        super.setFilters(getEmojiTextViewHelper().b.getFilters(inputFilterArr));
    }

    @Override // android.widget.TextView
    public void setFirstBaselineToTopHeight(int i) {
        if (Build.VERSION.SDK_INT >= 28) {
            getSuperCaller().o(i);
        } else {
            TextViewCompat.setFirstBaselineToTopHeight(this, i);
        }
    }

    @Override // android.widget.TextView
    public void setLastBaselineToBottomHeight(int i) {
        if (Build.VERSION.SDK_INT >= 28) {
            getSuperCaller().k(i);
        } else {
            TextViewCompat.setLastBaselineToBottomHeight(this, i);
        }
    }

    @Override // android.widget.TextView
    public void setLineHeight(int i, float f) {
        if (Build.VERSION.SDK_INT >= 34) {
            getSuperCaller().q(i, f);
        } else {
            TextViewCompat.setLineHeight(this, i, f);
        }
    }

    public void setPrecomputedText(PrecomputedTextCompat precomputedTextCompat) {
        TextViewCompat.setPrecomputedText(this, precomputedTextCompat);
    }

    public void setSupportBackgroundTintList(ColorStateList colorStateList) {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.h(colorStateList);
        }
    }

    public void setSupportBackgroundTintMode(PorterDuff.Mode mode) {
        x7 x7Var = this.mBackgroundTintHelper;
        if (x7Var != null) {
            x7Var.i(mode);
        }
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintList(ColorStateList colorStateList) {
        this.mTextHelper.l(colorStateList);
        this.mTextHelper.b();
    }

    @Override // defpackage.c32
    public void setSupportCompoundDrawablesTintMode(PorterDuff.Mode mode) {
        this.mTextHelper.m(mode);
        this.mTextHelper.b();
    }

    @Override // android.widget.TextView
    public void setTextAppearance(Context context, int i) {
        super.setTextAppearance(context, i);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.g(context, i);
        }
    }

    @Override // android.widget.TextView
    public void setTextClassifier(TextClassifier textClassifier) {
        x9 x9Var;
        if (Build.VERSION.SDK_INT >= 28 || (x9Var = this.mTextClassifierHelper) == null) {
            super.setTextClassifier(textClassifier);
        } else {
            x9Var.b = textClassifier;
        }
    }

    public void setTextFuture(Future<PrecomputedTextCompat> future) {
        this.mPrecomputedTextFuture = future;
        if (future != null) {
            requestLayout();
        }
    }

    public void setTextMetricsParamsCompat(PrecomputedTextCompat.Params params) {
        TextViewCompat.setTextMetricsParams(this, params);
    }

    @Override // android.widget.TextView
    public void setTextSize(int i, float f) {
        boolean z = wd2.c;
        if (z) {
            super.setTextSize(i, f);
            return;
        }
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            ma maVar = eaVar.i;
            if (z || maVar.f()) {
                return;
            }
            maVar.g(i, f);
        }
    }

    @Override // android.widget.TextView
    public void setTypeface(Typeface typeface, int i) {
        Typeface typefaceCreate;
        if (this.mIsSetTypefaceProcessing) {
            return;
        }
        if (typeface == null || i <= 0) {
            typefaceCreate = null;
        } else {
            Context context = getContext();
            boolean z = g72.DOWNLOADABLE_FALLBACK_DEBUG;
            if (context == null) {
                jj1.h("Context cannot be null");
                return;
            }
            typefaceCreate = Typeface.create(typeface, i);
        }
        this.mIsSetTypefaceProcessing = true;
        if (typefaceCreate != null) {
            typeface = typefaceCreate;
        }
        try {
            super.setTypeface(typeface, i);
        } finally {
            this.mIsSetTypefaceProcessing = false;
        }
    }

    @Override // android.widget.TextView
    public void setLineHeight(int i) {
        TextViewCompat.setLineHeight(this, i);
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesRelativeWithIntrinsicBounds(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawablesRelativeWithIntrinsicBounds(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    @Override // android.widget.TextView
    public void setCompoundDrawablesWithIntrinsicBounds(Drawable drawable, Drawable drawable2, Drawable drawable3, Drawable drawable4) {
        super.setCompoundDrawablesWithIntrinsicBounds(drawable, drawable2, drawable3, drawable4);
        ea eaVar = this.mTextHelper;
        if (eaVar != null) {
            eaVar.b();
        }
    }

    public AppCompatTextView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, R.attr.textViewStyle);
    }

    public AppCompatTextView(Context context) {
        this(context, null);
    }
}
