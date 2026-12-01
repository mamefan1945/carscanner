package androidx.appcompat.widget;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.content.Context;
import android.content.res.Configuration;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewPropertyAnimator;
import android.view.animation.DecelerateInterpolator;
import android.widget.AbsListView;
import android.widget.AdapterView;
import android.widget.HorizontalScrollView;
import android.widget.SpinnerAdapter;
import androidx.appcompat.app.ActionBar;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import defpackage.bg1;
import defpackage.lr1;
import defpackage.mr1;
import defpackage.nr1;
import defpackage.o1;
import defpackage.of1;
import defpackage.qf;
import defpackage.v9;
import defpackage.w23;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ScrollingTabContainerView extends HorizontalScrollView implements AdapterView.OnItemSelectedListener {
    public static final DecelerateInterpolator j = new DecelerateInterpolator();
    public w23 a;
    public mr1 b;
    public final LinearLayoutCompat c;
    public v9 d;
    public boolean e;
    public int f;
    public int g;
    public int h;
    public int i;
    protected final VisibilityAnimListener mVisAnimListener;
    protected ViewPropertyAnimator mVisibilityAnim;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public class VisibilityAnimListener extends AnimatorListenerAdapter {
        public boolean a = false;
        public int b;

        public VisibilityAnimListener() {
        }

        @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
        public final void onAnimationCancel(Animator animator) {
            this.a = true;
        }

        @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
        public final void onAnimationEnd(Animator animator) {
            if (this.a) {
                return;
            }
            ScrollingTabContainerView scrollingTabContainerView = ScrollingTabContainerView.this;
            scrollingTabContainerView.mVisibilityAnim = null;
            scrollingTabContainerView.setVisibility(this.b);
        }

        @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
        public final void onAnimationStart(Animator animator) {
            ScrollingTabContainerView.this.setVisibility(0);
            this.a = false;
        }

        public VisibilityAnimListener withFinalVisibility(ViewPropertyAnimator viewPropertyAnimator, int i) {
            this.b = i;
            ScrollingTabContainerView.this.mVisibilityAnim = viewPropertyAnimator;
            return this;
        }
    }

    public ScrollingTabContainerView(Context context) {
        super(context);
        this.mVisAnimListener = new VisibilityAnimListener();
        setHorizontalScrollBarEnabled(false);
        o1 o1VarA = o1.a(context);
        setContentHeight(o1VarA.c());
        this.g = o1VarA.a.getResources().getDimensionPixelSize(bg1.abc_action_bar_stacked_tab_max_width);
        LinearLayoutCompat linearLayoutCompat = new LinearLayoutCompat(getContext(), null, of1.actionBarTabBarStyle);
        linearLayoutCompat.setMeasureWithLargestChildEnabled(true);
        linearLayoutCompat.setGravity(17);
        linearLayoutCompat.setLayoutParams(new LinearLayoutCompat.LayoutParams(-2, -1));
        this.c = linearLayoutCompat;
        addView(linearLayoutCompat, new ViewGroup.LayoutParams(-2, -1));
    }

    public final nr1 a(ActionBar.Tab tab, boolean z) {
        nr1 nr1Var = new nr1(this, getContext(), tab, z);
        if (z) {
            nr1Var.setBackgroundDrawable(null);
            nr1Var.setLayoutParams(new AbsListView.LayoutParams(-1, this.h));
            return nr1Var;
        }
        nr1Var.setFocusable(true);
        mr1 mr1Var = this.b;
        if (mr1Var == null) {
            mr1Var = new mr1(this);
            this.b = mr1Var;
        }
        nr1Var.setOnClickListener(mr1Var);
        return nr1Var;
    }

    public void addTab(ActionBar.Tab tab, boolean z) {
        nr1 nr1VarA = a(tab, false);
        this.c.addView(nr1VarA, new LinearLayoutCompat.LayoutParams(0, -1, 1.0f));
        v9 v9Var = this.d;
        if (v9Var != null) {
            ((lr1) v9Var.getAdapter()).notifyDataSetChanged();
        }
        if (z) {
            nr1VarA.setSelected(true);
        }
        if (this.e) {
            requestLayout();
        }
    }

    public void animateToTab(int i) {
        View childAt = this.c.getChildAt(i);
        Runnable runnable = this.a;
        if (runnable != null) {
            removeCallbacks(runnable);
        }
        w23 w23Var = new w23(this, childAt, (byte) 13, false);
        this.a = w23Var;
        post(w23Var);
    }

    public void animateToVisibility(int i) {
        ViewPropertyAnimator viewPropertyAnimator = this.mVisibilityAnim;
        if (viewPropertyAnimator != null) {
            viewPropertyAnimator.cancel();
        }
        DecelerateInterpolator decelerateInterpolator = j;
        if (i != 0) {
            ViewPropertyAnimator viewPropertyAnimatorAlpha = animate().alpha(qf.HUE_RED);
            viewPropertyAnimatorAlpha.setDuration(200L);
            viewPropertyAnimatorAlpha.setInterpolator(decelerateInterpolator);
            viewPropertyAnimatorAlpha.setListener(this.mVisAnimListener.withFinalVisibility(viewPropertyAnimatorAlpha, i));
            viewPropertyAnimatorAlpha.start();
            return;
        }
        if (getVisibility() != 0) {
            setAlpha(qf.HUE_RED);
        }
        ViewPropertyAnimator viewPropertyAnimatorAlpha2 = animate().alpha(1.0f);
        viewPropertyAnimatorAlpha2.setDuration(200L);
        viewPropertyAnimatorAlpha2.setInterpolator(decelerateInterpolator);
        viewPropertyAnimatorAlpha2.setListener(this.mVisAnimListener.withFinalVisibility(viewPropertyAnimatorAlpha2, i));
        viewPropertyAnimatorAlpha2.start();
    }

    public final void b() {
        v9 v9Var = this.d;
        if (v9Var == null || v9Var.getParent() != this) {
            return;
        }
        removeView(this.d);
        addView(this.c, new ViewGroup.LayoutParams(-2, -1));
        setTabSelected(this.d.getSelectedItemPosition());
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onAttachedToWindow() {
        super.onAttachedToWindow();
        w23 w23Var = this.a;
        if (w23Var != null) {
            post(w23Var);
        }
    }

    @Override // android.view.View
    public final void onConfigurationChanged(Configuration configuration) {
        super.onConfigurationChanged(configuration);
        o1 o1VarA = o1.a(getContext());
        setContentHeight(o1VarA.c());
        this.g = o1VarA.a.getResources().getDimensionPixelSize(bg1.abc_action_bar_stacked_tab_max_width);
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        w23 w23Var = this.a;
        if (w23Var != null) {
            removeCallbacks(w23Var);
        }
    }

    @Override // android.widget.AdapterView.OnItemSelectedListener
    public void onItemSelected(AdapterView<?> adapterView, View view, int i, long j2) {
        ((nr1) view).a.select();
    }

    @Override // android.widget.HorizontalScrollView, android.widget.FrameLayout, android.view.View
    public void onMeasure(int i, int i2) {
        int size;
        int mode = View.MeasureSpec.getMode(i);
        boolean z = mode == 1073741824;
        setFillViewport(z);
        LinearLayoutCompat linearLayoutCompat = this.c;
        int childCount = linearLayoutCompat.getChildCount();
        if (childCount <= 1 || !(mode == 1073741824 || mode == Integer.MIN_VALUE)) {
            this.f = -1;
        } else {
            if (childCount > 2) {
                size = (int) (View.MeasureSpec.getSize(i) * 0.4f);
                this.f = size;
            } else {
                size = View.MeasureSpec.getSize(i) / 2;
                this.f = size;
            }
            this.f = Math.min(size, this.g);
        }
        int iMakeMeasureSpec = View.MeasureSpec.makeMeasureSpec(this.h, BasicMeasure.EXACTLY);
        if (z || !this.e) {
            b();
        } else {
            linearLayoutCompat.measure(0, iMakeMeasureSpec);
            if (linearLayoutCompat.getMeasuredWidth() > View.MeasureSpec.getSize(i)) {
                v9 v9Var = this.d;
                if (v9Var == null || v9Var.getParent() != this) {
                    if (this.d == null) {
                        v9 v9Var2 = new v9(getContext(), null, of1.actionDropDownStyle);
                        v9Var2.setLayoutParams(new LinearLayoutCompat.LayoutParams(-2, -1));
                        v9Var2.setOnItemSelectedListener(this);
                        this.d = v9Var2;
                    }
                    removeView(linearLayoutCompat);
                    addView(this.d, new ViewGroup.LayoutParams(-2, -1));
                    if (this.d.getAdapter() == null) {
                        this.d.setAdapter((SpinnerAdapter) new lr1(this));
                    }
                    Runnable runnable = this.a;
                    if (runnable != null) {
                        removeCallbacks(runnable);
                        this.a = null;
                    }
                    this.d.setSelection(this.i);
                }
            } else {
                b();
            }
        }
        int measuredWidth = getMeasuredWidth();
        super.onMeasure(i, iMakeMeasureSpec);
        int measuredWidth2 = getMeasuredWidth();
        if (!z || measuredWidth == measuredWidth2) {
            return;
        }
        setTabSelected(this.i);
    }

    public void removeAllTabs() {
        this.c.removeAllViews();
        v9 v9Var = this.d;
        if (v9Var != null) {
            ((lr1) v9Var.getAdapter()).notifyDataSetChanged();
        }
        if (this.e) {
            requestLayout();
        }
    }

    public void removeTabAt(int i) {
        this.c.removeViewAt(i);
        v9 v9Var = this.d;
        if (v9Var != null) {
            ((lr1) v9Var.getAdapter()).notifyDataSetChanged();
        }
        if (this.e) {
            requestLayout();
        }
    }

    public void setAllowCollapse(boolean z) {
        this.e = z;
    }

    public void setContentHeight(int i) {
        this.h = i;
        requestLayout();
    }

    public void setTabSelected(int i) {
        this.i = i;
        LinearLayoutCompat linearLayoutCompat = this.c;
        int childCount = linearLayoutCompat.getChildCount();
        int i2 = 0;
        while (i2 < childCount) {
            View childAt = linearLayoutCompat.getChildAt(i2);
            boolean z = i2 == i;
            childAt.setSelected(z);
            if (z) {
                animateToTab(i);
            }
            i2++;
        }
        v9 v9Var = this.d;
        if (v9Var == null || i < 0) {
            return;
        }
        v9Var.setSelection(i);
    }

    public void updateTab(int i) {
        ((nr1) this.c.getChildAt(i)).a();
        v9 v9Var = this.d;
        if (v9Var != null) {
            ((lr1) v9Var.getAdapter()).notifyDataSetChanged();
        }
        if (this.e) {
            requestLayout();
        }
    }

    @Override // android.widget.AdapterView.OnItemSelectedListener
    public void onNothingSelected(AdapterView<?> adapterView) {
    }

    public void addTab(ActionBar.Tab tab, int i, boolean z) {
        nr1 nr1VarA = a(tab, false);
        this.c.addView(nr1VarA, i, new LinearLayoutCompat.LayoutParams(0, -1, 1.0f));
        v9 v9Var = this.d;
        if (v9Var != null) {
            ((lr1) v9Var.getAdapter()).notifyDataSetChanged();
        }
        if (z) {
            nr1VarA.setSelected(true);
        }
        if (this.e) {
            requestLayout();
        }
    }
}
