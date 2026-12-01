package defpackage;

import android.R;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.os.Parcelable;
import android.util.AttributeSet;
import android.util.Log;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import android.widget.ArrayAdapter;
import android.widget.ListAdapter;
import android.widget.Spinner;
import android.widget.SpinnerAdapter;
import android.widget.ThemedSpinnerAdapter;
import androidx.appcompat.content.res.AppCompatResources;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class v9 extends Spinner {
    public static final int[] i = {R.attr.spinnerMode};
    public final x7 a;
    public final Context b;
    public final l9 c;
    public SpinnerAdapter d;
    public final boolean e;
    public final u9 f;
    public int g;
    public final Rect h;

    /* JADX WARN: Code duplicated, block: B:26:0x0062 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:28:0x0065  */
    /* JADX WARN: Code duplicated, block: B:29:0x009d  */
    /* JADX WARN: Code duplicated, block: B:32:0x00b4  */
    /* JADX WARN: Code duplicated, block: B:35:0x00cd  */
    /* JADX WARN: Code duplicated, block: B:39:0x00da  */
    public v9(Context context, AttributeSet attributeSet, int i2) throws Throwable {
        TypedArray typedArrayObtainStyledAttributes;
        CharSequence[] textArray;
        SpinnerAdapter spinnerAdapter;
        super(context, attributeSet, i2);
        this.h = new Rect();
        z12.a(this, getContext());
        a32 a32VarF = a32.f(context, attributeSet, ni1.Spinner, i2);
        TypedArray typedArray = a32VarF.b;
        this.a = new x7(this);
        int resourceId = typedArray.getResourceId(ni1.Spinner_popupTheme, 0);
        if (resourceId != 0) {
            this.b = new rs(context, resourceId);
        } else {
            this.b = context;
        }
        int i3 = -1;
        TypedArray typedArray2 = null;
        try {
            typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, i, i2, 0);
            try {
                try {
                    if (typedArrayObtainStyledAttributes.hasValue(0)) {
                        i3 = typedArrayObtainStyledAttributes.getInt(0, 0);
                    }
                } catch (Throwable th) {
                    th = th;
                    typedArray2 = typedArrayObtainStyledAttributes;
                    if (typedArray2 != null) {
                        typedArray2.recycle();
                    }
                    throw th;
                }
            } catch (Exception e) {
                e = e;
                Log.i("AppCompatSpinner", "Could not read android:spinnerMode", e);
                if (typedArrayObtainStyledAttributes != null) {
                }
                if (i3 != 0) {
                    o9 o9Var = new o9(this);
                    this.f = o9Var;
                    o9Var.c = typedArray.getString(ni1.Spinner_android_prompt);
                } else if (i3 == 1) {
                    s9 s9Var = new s9(this, this.b, attributeSet, i2);
                    a32 a32VarF2 = a32.f(this.b, attributeSet, ni1.Spinner, i2);
                    this.g = a32VarF2.b.getLayoutDimension(ni1.Spinner_android_dropDownWidth, -2);
                    s9Var.setBackgroundDrawable(a32VarF2.b(ni1.Spinner_android_popupBackground));
                    s9Var.D = typedArray.getString(ni1.Spinner_android_prompt);
                    a32VarF2.g();
                    this.f = s9Var;
                    this.c = new l9(this, this, s9Var);
                }
                textArray = typedArray.getTextArray(ni1.Spinner_android_entries);
                if (textArray != null) {
                    ArrayAdapter arrayAdapter = new ArrayAdapter(context, R.layout.simple_spinner_item, textArray);
                    arrayAdapter.setDropDownViewResource(ih1.support_simple_spinner_dropdown_item);
                    setAdapter((SpinnerAdapter) arrayAdapter);
                }
                a32VarF.g();
                this.e = true;
                spinnerAdapter = this.d;
                if (spinnerAdapter != null) {
                    setAdapter(spinnerAdapter);
                    this.d = null;
                }
                this.a.d(attributeSet, i2);
            }
        } catch (Exception e2) {
            e = e2;
            typedArrayObtainStyledAttributes = null;
        } catch (Throwable th2) {
            th = th2;
            if (typedArray2 != null) {
                typedArray2.recycle();
            }
            throw th;
        }
        typedArrayObtainStyledAttributes.recycle();
        if (i3 != 0) {
            o9 o9Var2 = new o9(this);
            this.f = o9Var2;
            o9Var2.c = typedArray.getString(ni1.Spinner_android_prompt);
        } else if (i3 == 1) {
            s9 s9Var2 = new s9(this, this.b, attributeSet, i2);
            a32 a32VarF3 = a32.f(this.b, attributeSet, ni1.Spinner, i2);
            this.g = a32VarF3.b.getLayoutDimension(ni1.Spinner_android_dropDownWidth, -2);
            s9Var2.setBackgroundDrawable(a32VarF3.b(ni1.Spinner_android_popupBackground));
            s9Var2.D = typedArray.getString(ni1.Spinner_android_prompt);
            a32VarF3.g();
            this.f = s9Var2;
            this.c = new l9(this, this, s9Var2);
        }
        textArray = typedArray.getTextArray(ni1.Spinner_android_entries);
        if (textArray != null) {
            ArrayAdapter arrayAdapter2 = new ArrayAdapter(context, R.layout.simple_spinner_item, textArray);
            arrayAdapter2.setDropDownViewResource(ih1.support_simple_spinner_dropdown_item);
            setAdapter((SpinnerAdapter) arrayAdapter2);
        }
        a32VarF.g();
        this.e = true;
        spinnerAdapter = this.d;
        if (spinnerAdapter != null) {
            setAdapter(spinnerAdapter);
            this.d = null;
        }
        this.a.d(attributeSet, i2);
    }

    public final int a(SpinnerAdapter spinnerAdapter, Drawable drawable) {
        int i2 = 0;
        if (spinnerAdapter == null) {
            return 0;
        }
        int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(getMeasuredWidth(), 0);
        int iMakeMeasureSpec2 = View.MeasureSpec.makeMeasureSpec(getMeasuredHeight(), 0);
        int iMax = Math.max(0, getSelectedItemPosition());
        int iMin = Math.min(spinnerAdapter.getCount(), iMax + 15);
        View view = null;
        int iMax2 = 0;
        for (int iMax3 = Math.max(0, iMax - (15 - (iMin - iMax))); iMax3 < iMin; iMax3++) {
            int itemViewType = spinnerAdapter.getItemViewType(iMax3);
            if (itemViewType != i2) {
                view = null;
                i2 = itemViewType;
            }
            view = spinnerAdapter.getView(iMax3, view, this);
            if (view.getLayoutParams() == null) {
                view.setLayoutParams(new ViewGroup.LayoutParams(-2, -2));
            }
            view.measure(iMakeMeasureSpec, iMakeMeasureSpec2);
            iMax2 = Math.max(iMax2, view.getMeasuredWidth());
        }
        if (drawable == null) {
            return iMax2;
        }
        Rect rect = this.h;
        drawable.getPadding(rect);
        return rect.left + rect.right + iMax2;
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void drawableStateChanged() {
        super.drawableStateChanged();
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.a();
        }
    }

    @Override // android.widget.Spinner
    public int getDropDownHorizontalOffset() {
        u9 u9Var = this.f;
        return u9Var != null ? u9Var.c() : super.getDropDownHorizontalOffset();
    }

    @Override // android.widget.Spinner
    public int getDropDownVerticalOffset() {
        u9 u9Var = this.f;
        return u9Var != null ? u9Var.n() : super.getDropDownVerticalOffset();
    }

    @Override // android.widget.Spinner
    public int getDropDownWidth() {
        return this.f != null ? this.g : super.getDropDownWidth();
    }

    public final u9 getInternalPopup() {
        return this.f;
    }

    @Override // android.widget.Spinner
    public Drawable getPopupBackground() {
        u9 u9Var = this.f;
        return u9Var != null ? u9Var.g() : super.getPopupBackground();
    }

    @Override // android.widget.Spinner
    public Context getPopupContext() {
        return this.b;
    }

    @Override // android.widget.Spinner
    public CharSequence getPrompt() {
        u9 u9Var = this.f;
        return u9Var != null ? u9Var.f() : super.getPrompt();
    }

    public ColorStateList getSupportBackgroundTintList() {
        x7 x7Var = this.a;
        if (x7Var != null) {
            return x7Var.b();
        }
        return null;
    }

    public PorterDuff.Mode getSupportBackgroundTintMode() {
        x7 x7Var = this.a;
        if (x7Var != null) {
            return x7Var.c();
        }
        return null;
    }

    @Override // android.widget.Spinner, android.widget.AdapterView, android.view.ViewGroup, android.view.View
    public final void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        u9 u9Var = this.f;
        if (u9Var == null || !u9Var.a()) {
            return;
        }
        u9Var.dismiss();
    }

    @Override // android.widget.Spinner, android.widget.AbsSpinner, android.view.View
    public final void onMeasure(int i2, int i3) {
        super.onMeasure(i2, i3);
        if (this.f == null || View.MeasureSpec.getMode(i2) != Integer.MIN_VALUE) {
            return;
        }
        setMeasuredDimension(Math.min(Math.max(getMeasuredWidth(), a(getAdapter(), getBackground())), View.MeasureSpec.getSize(i2)), getMeasuredHeight());
    }

    @Override // android.widget.Spinner, android.widget.AbsSpinner, android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        ViewTreeObserver viewTreeObserver;
        t9 t9Var = (t9) parcelable;
        super.onRestoreInstanceState(t9Var.getSuperState());
        if (!t9Var.a || (viewTreeObserver = getViewTreeObserver()) == null) {
            return;
        }
        viewTreeObserver.addOnGlobalLayoutListener(new m9(this, (byte) 0));
    }

    @Override // android.widget.Spinner, android.widget.AbsSpinner, android.view.View
    public final Parcelable onSaveInstanceState() {
        t9 t9Var = new t9(super.onSaveInstanceState());
        u9 u9Var = this.f;
        t9Var.a = u9Var != null && u9Var.a();
        return t9Var;
    }

    @Override // android.widget.Spinner, android.view.View
    public final boolean onTouchEvent(MotionEvent motionEvent) {
        l9 l9Var = this.c;
        if (l9Var == null || !l9Var.onTouch(this, motionEvent)) {
            return super.onTouchEvent(motionEvent);
        }
        return true;
    }

    @Override // android.widget.Spinner, android.view.View
    public final boolean performClick() {
        u9 u9Var = this.f;
        if (u9Var == null) {
            return super.performClick();
        }
        if (u9Var.a()) {
            return true;
        }
        u9Var.m(getTextDirection(), getTextAlignment());
        return true;
    }

    @Override // android.widget.AdapterView
    public void setAdapter(SpinnerAdapter spinnerAdapter) {
        if (!this.e) {
            this.d = spinnerAdapter;
            return;
        }
        super.setAdapter(spinnerAdapter);
        u9 u9Var = this.f;
        if (u9Var != null) {
            Context context = this.b;
            if (context == null) {
                context = getContext();
            }
            Resources.Theme theme = context.getTheme();
            p9 p9Var = new p9();
            p9Var.a = spinnerAdapter;
            if (spinnerAdapter instanceof ListAdapter) {
                p9Var.b = (ListAdapter) spinnerAdapter;
            }
            if (theme != null && (spinnerAdapter instanceof ThemedSpinnerAdapter)) {
                n9.a((ThemedSpinnerAdapter) spinnerAdapter, theme);
            }
            u9Var.o(p9Var);
        }
    }

    @Override // android.view.View
    public void setBackgroundDrawable(Drawable drawable) {
        super.setBackgroundDrawable(drawable);
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.e();
        }
    }

    @Override // android.view.View
    public void setBackgroundResource(int i2) {
        super.setBackgroundResource(i2);
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.f(i2);
        }
    }

    @Override // android.widget.Spinner
    public void setDropDownHorizontalOffset(int i2) {
        u9 u9Var = this.f;
        if (u9Var == null) {
            super.setDropDownHorizontalOffset(i2);
        } else {
            u9Var.l(i2);
            u9Var.d(i2);
        }
    }

    @Override // android.widget.Spinner
    public void setDropDownVerticalOffset(int i2) {
        u9 u9Var = this.f;
        if (u9Var != null) {
            u9Var.k(i2);
        } else {
            super.setDropDownVerticalOffset(i2);
        }
    }

    @Override // android.widget.Spinner
    public void setDropDownWidth(int i2) {
        if (this.f != null) {
            this.g = i2;
        } else {
            super.setDropDownWidth(i2);
        }
    }

    @Override // android.widget.Spinner
    public void setPopupBackgroundDrawable(Drawable drawable) {
        u9 u9Var = this.f;
        if (u9Var != null) {
            u9Var.setBackgroundDrawable(drawable);
        } else {
            super.setPopupBackgroundDrawable(drawable);
        }
    }

    @Override // android.widget.Spinner
    public void setPopupBackgroundResource(int i2) {
        setPopupBackgroundDrawable(AppCompatResources.getDrawable(getPopupContext(), i2));
    }

    @Override // android.widget.Spinner
    public void setPrompt(CharSequence charSequence) {
        u9 u9Var = this.f;
        if (u9Var != null) {
            u9Var.j(charSequence);
        } else {
            super.setPrompt(charSequence);
        }
    }

    public void setSupportBackgroundTintList(ColorStateList colorStateList) {
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.h(colorStateList);
        }
    }

    public void setSupportBackgroundTintMode(PorterDuff.Mode mode) {
        x7 x7Var = this.a;
        if (x7Var != null) {
            x7Var.i(mode);
        }
    }

    public v9(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.spinnerStyle);
    }
}
