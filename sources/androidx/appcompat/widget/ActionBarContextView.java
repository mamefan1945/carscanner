package androidx.appcompat.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.TextView;
import androidx.appcompat.view.ActionMode;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewPropertyAnimatorCompat;
import defpackage.a32;
import defpackage.i1;
import defpackage.ih1;
import defpackage.my1;
import defpackage.ni1;
import defpackage.of1;
import defpackage.rg1;
import defpackage.s1;
import defpackage.wd2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ActionBarContextView extends defpackage.c {
    public CharSequence c;
    public CharSequence d;
    public View e;
    public View f;
    public View g;
    public LinearLayout h;
    public TextView i;
    public TextView j;
    public final int k;
    public final int l;
    public boolean m;
    public final int n;

    public ActionBarContextView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        a32 a32VarF = a32.f(context, attributeSet, ni1.ActionMode, i);
        setBackground(a32VarF.b(ni1.ActionMode_background));
        int i2 = ni1.ActionMode_titleTextStyle;
        TypedArray typedArray = a32VarF.b;
        this.k = typedArray.getResourceId(i2, 0);
        this.l = typedArray.getResourceId(ni1.ActionMode_subtitleTextStyle, 0);
        this.mContentHeight = typedArray.getLayoutDimension(ni1.ActionMode_height, 0);
        this.n = typedArray.getResourceId(ni1.ActionMode_closeItemLayout, ih1.abc_action_mode_close_item_material);
        a32VarF.g();
    }

    public final void e(ActionMode actionMode) {
        View view = this.e;
        byte b = 0;
        if (view == null) {
            View viewInflate = LayoutInflater.from(getContext()).inflate(this.n, (ViewGroup) this, false);
            this.e = viewInflate;
            addView(viewInflate);
        } else if (view.getParent() == null) {
            addView(this.e);
        }
        View viewFindViewById = this.e.findViewById(rg1.action_mode_close_button);
        this.f = viewFindViewById;
        viewFindViewById.setOnClickListener(new i1(actionMode, b));
        MenuBuilder menuBuilder = (MenuBuilder) actionMode.getMenu();
        a aVar = this.mActionMenuPresenter;
        if (aVar != null) {
            aVar.j();
            s1 s1Var = aVar.p;
            if (s1Var != null && s1Var.b()) {
                s1Var.i.dismiss();
            }
        }
        a aVar2 = new a(getContext());
        this.mActionMenuPresenter = aVar2;
        aVar2.h = true;
        aVar2.i = true;
        ViewGroup.LayoutParams layoutParams = new ViewGroup.LayoutParams(-2, -1);
        menuBuilder.addMenuPresenter(this.mActionMenuPresenter, this.mPopupContext);
        ActionMenuView actionMenuView = (ActionMenuView) this.mActionMenuPresenter.getMenuView(this);
        this.mMenuView = actionMenuView;
        actionMenuView.setBackground(null);
        addView(this.mMenuView, layoutParams);
    }

    public final void f() {
        if (this.h == null) {
            LayoutInflater.from(getContext()).inflate(ih1.abc_action_bar_title_item, this);
            LinearLayout linearLayout = (LinearLayout) getChildAt(getChildCount() - 1);
            this.h = linearLayout;
            this.i = (TextView) linearLayout.findViewById(rg1.action_bar_title);
            this.j = (TextView) this.h.findViewById(rg1.action_bar_subtitle);
            int i = this.k;
            if (i != 0) {
                this.i.setTextAppearance(getContext(), i);
            }
            int i2 = this.l;
            if (i2 != 0) {
                this.j.setTextAppearance(getContext(), i2);
            }
        }
        this.i.setText(this.c);
        this.j.setText(this.d);
        boolean zIsEmpty = TextUtils.isEmpty(this.c);
        boolean zIsEmpty2 = TextUtils.isEmpty(this.d);
        this.j.setVisibility(!zIsEmpty2 ? 0 : 8);
        this.h.setVisibility((zIsEmpty && zIsEmpty2) ? 8 : 0);
        if (this.h.getParent() == null) {
            addView(this.h);
        }
    }

    public final void g() {
        removeAllViews();
        this.g = null;
        this.mMenuView = null;
        this.mActionMenuPresenter = null;
        View view = this.f;
        if (view != null) {
            view.setOnClickListener(null);
        }
    }

    @Override // android.view.ViewGroup
    public final ViewGroup.LayoutParams generateDefaultLayoutParams() {
        return new ViewGroup.MarginLayoutParams(-1, -2);
    }

    @Override // android.view.ViewGroup
    public final ViewGroup.LayoutParams generateLayoutParams(AttributeSet attributeSet) {
        return new ViewGroup.MarginLayoutParams(getContext(), attributeSet);
    }

    public int getAnimatedVisibility() {
        return this.mVisibilityAnim != null ? this.mVisAnimListener.b : getVisibility();
    }

    public int getContentHeight() {
        return this.mContentHeight;
    }

    public CharSequence getSubtitle() {
        return this.d;
    }

    public CharSequence getTitle() {
        return this.c;
    }

    public final void h() {
        a aVar = this.mActionMenuPresenter;
        if (aVar != null) {
            aVar.n();
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        a aVar = this.mActionMenuPresenter;
        if (aVar != null) {
            aVar.j();
            s1 s1Var = this.mActionMenuPresenter.p;
            if (s1Var == null || !s1Var.b()) {
                return;
            }
            s1Var.i.dismiss();
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
        boolean z2 = wd2.a;
        boolean z3 = getLayoutDirection() == 1;
        int paddingRight = z3 ? (i3 - i) - getPaddingRight() : getPaddingLeft();
        int paddingTop = getPaddingTop();
        int paddingTop2 = ((i4 - i2) - getPaddingTop()) - getPaddingBottom();
        View view = this.e;
        if (view != null && view.getVisibility() != 8) {
            ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) this.e.getLayoutParams();
            int i5 = z3 ? marginLayoutParams.rightMargin : marginLayoutParams.leftMargin;
            int i6 = z3 ? marginLayoutParams.leftMargin : marginLayoutParams.rightMargin;
            int i7 = z3 ? paddingRight - i5 : paddingRight + i5;
            int iD = defpackage.c.d(this.e, z3, i7, paddingTop, paddingTop2) + i7;
            paddingRight = z3 ? iD - i6 : iD + i6;
        }
        LinearLayout linearLayout = this.h;
        if (linearLayout != null && this.g == null && linearLayout.getVisibility() != 8) {
            paddingRight += defpackage.c.d(this.h, z3, paddingRight, paddingTop, paddingTop2);
        }
        View view2 = this.g;
        if (view2 != null) {
            defpackage.c.d(view2, z3, paddingRight, paddingTop, paddingTop2);
        }
        int paddingLeft = z3 ? getPaddingLeft() : (i3 - i) - getPaddingRight();
        ActionMenuView actionMenuView = this.mMenuView;
        if (actionMenuView != null) {
            defpackage.c.d(actionMenuView, !z3, paddingLeft, paddingTop, paddingTop2);
        }
    }

    @Override // android.view.View
    public final void onMeasure(int i, int i2) {
        int mode = View.MeasureSpec.getMode(i);
        int i3 = BasicMeasure.EXACTLY;
        if (mode != 1073741824) {
            my1.k(getClass().getSimpleName().concat(" can only be used with android:layout_width=\"match_parent\" (or fill_parent)"));
            return;
        }
        if (View.MeasureSpec.getMode(i2) == 0) {
            my1.k(getClass().getSimpleName().concat(" can only be used with android:layout_height=\"wrap_content\""));
            return;
        }
        int size = View.MeasureSpec.getSize(i);
        int size2 = this.mContentHeight;
        if (size2 <= 0) {
            size2 = View.MeasureSpec.getSize(i2);
        }
        int paddingBottom = getPaddingBottom() + getPaddingTop();
        int paddingLeft = (size - getPaddingLeft()) - getPaddingRight();
        int iMin = size2 - paddingBottom;
        int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(iMin, Integer.MIN_VALUE);
        View view = this.e;
        if (view != null) {
            int iC = defpackage.c.c(view, paddingLeft, iMakeMeasureSpec);
            ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) this.e.getLayoutParams();
            paddingLeft = iC - (marginLayoutParams.leftMargin + marginLayoutParams.rightMargin);
        }
        ActionMenuView actionMenuView = this.mMenuView;
        if (actionMenuView != null && actionMenuView.getParent() == this) {
            paddingLeft = defpackage.c.c(this.mMenuView, paddingLeft, iMakeMeasureSpec);
        }
        LinearLayout linearLayout = this.h;
        if (linearLayout != null && this.g == null) {
            if (this.m) {
                this.h.measure(View.MeasureSpec.makeMeasureSpec(0, 0), iMakeMeasureSpec);
                int measuredWidth = this.h.getMeasuredWidth();
                boolean z = measuredWidth <= paddingLeft;
                if (z) {
                    paddingLeft -= measuredWidth;
                }
                this.h.setVisibility(z ? 0 : 8);
            } else {
                paddingLeft = defpackage.c.c(linearLayout, paddingLeft, iMakeMeasureSpec);
            }
        }
        View view2 = this.g;
        if (view2 != null) {
            ViewGroup.LayoutParams layoutParams = view2.getLayoutParams();
            int i4 = layoutParams.width;
            int i5 = i4 != -2 ? 1073741824 : Integer.MIN_VALUE;
            if (i4 >= 0) {
                paddingLeft = Math.min(i4, paddingLeft);
            }
            int i6 = layoutParams.height;
            if (i6 == -2) {
                i3 = Integer.MIN_VALUE;
            }
            if (i6 >= 0) {
                iMin = Math.min(i6, iMin);
            }
            this.g.measure(View.MeasureSpec.makeMeasureSpec(paddingLeft, i5), View.MeasureSpec.makeMeasureSpec(iMin, i3));
        }
        if (this.mContentHeight > 0) {
            setMeasuredDimension(size, size2);
            return;
        }
        int childCount = getChildCount();
        int i7 = 0;
        for (int i8 = 0; i8 < childCount; i8++) {
            int measuredHeight = getChildAt(i8).getMeasuredHeight() + paddingBottom;
            if (measuredHeight > i7) {
                i7 = measuredHeight;
            }
        }
        setMeasuredDimension(size, i7);
    }

    @Override // defpackage.c
    public void setContentHeight(int i) {
        this.mContentHeight = i;
    }

    public void setCustomView(View view) {
        LinearLayout linearLayout;
        View view2 = this.g;
        if (view2 != null) {
            removeView(view2);
        }
        this.g = view;
        if (view != null && (linearLayout = this.h) != null) {
            removeView(linearLayout);
            this.h = null;
        }
        if (view != null) {
            addView(view);
        }
        requestLayout();
    }

    public void setSubtitle(CharSequence charSequence) {
        this.d = charSequence;
        f();
    }

    public void setTitle(CharSequence charSequence) {
        this.c = charSequence;
        f();
        ViewCompat.setAccessibilityPaneTitle(this, charSequence);
    }

    public void setTitleOptional(boolean z) {
        if (z != this.m) {
            requestLayout();
        }
        this.m = z;
    }

    @Override // defpackage.c, android.view.View
    public /* bridge */ /* synthetic */ void setVisibility(int i) {
        super.setVisibility(i);
    }

    @Override // defpackage.c
    public /* bridge */ /* synthetic */ ViewPropertyAnimatorCompat setupAnimatorToVisibility(int i, long j) {
        return super.setupAnimatorToVisibility(i, j);
    }

    @Override // android.view.ViewGroup
    public final boolean shouldDelayChildPressedState() {
        return false;
    }

    public ActionBarContextView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, of1.actionModeStyle);
    }

    public ActionBarContextView(Context context) {
        this(context, null);
    }
}
