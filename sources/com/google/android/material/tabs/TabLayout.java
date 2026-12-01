package com.google.android.material.tabs;

import android.R;
import android.animation.Animator;
import android.animation.TimeInterpolator;
import android.animation.ValueAnimator;
import android.content.Context;
import android.content.res.ColorStateList;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.PorterDuff;
import android.graphics.Rect;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.GradientDrawable;
import android.graphics.drawable.RippleDrawable;
import android.os.Build;
import android.text.Layout;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.util.Log;
import android.view.LayoutInflater;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import android.view.accessibility.AccessibilityNodeInfo;
import android.widget.FrameLayout;
import android.widget.HorizontalScrollView;
import android.widget.ImageView;
import android.widget.LinearLayout;
import android.widget.TextView;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.widget.TooltipCompat;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.PointerIconCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.core.widget.TextViewCompat;
import androidx.viewpager.widget.PagerAdapter;
import androidx.viewpager.widget.ViewPager;
import com.google.android.material.badge.BadgeDrawable;
import com.google.android.material.shape.MaterialShapeDrawable;
import defpackage.ag1;
import defpackage.b43;
import defpackage.bm1;
import defpackage.bw0;
import defpackage.de;
import defpackage.di1;
import defpackage.dx0;
import defpackage.e03;
import defpackage.g30;
import defpackage.gc1;
import defpackage.hc1;
import defpackage.hh1;
import defpackage.jj1;
import defpackage.k7;
import defpackage.my1;
import defpackage.nf1;
import defpackage.ni1;
import defpackage.nx0;
import defpackage.oc2;
import defpackage.qf;
import defpackage.qh1;
import defpackage.rx0;
import defpackage.s02;
import defpackage.t02;
import defpackage.u00;
import defpackage.uh1;
import defpackage.v02;
import defpackage.vd2;
import defpackage.xe;
import defpackage.y12;
import defpackage.ys0;
import java.util.ArrayList;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@oc2
public class TabLayout extends HorizontalScrollView {
    public static final int GRAVITY_CENTER = 1;
    public static final int GRAVITY_FILL = 0;
    public static final int GRAVITY_START = 2;
    public static final int INDICATOR_ANIMATION_MODE_ELASTIC = 1;
    public static final int INDICATOR_ANIMATION_MODE_FADE = 2;
    public static final int INDICATOR_ANIMATION_MODE_LINEAR = 0;
    public static final int INDICATOR_GRAVITY_BOTTOM = 0;
    public static final int INDICATOR_GRAVITY_CENTER = 1;
    public static final int INDICATOR_GRAVITY_STRETCH = 3;
    public static final int INDICATOR_GRAVITY_TOP = 2;
    public static final int MODE_AUTO = 2;
    public static final int MODE_FIXED = 1;
    public static final int MODE_SCROLLABLE = 0;
    public static final int TAB_LABEL_VISIBILITY_LABELED = 1;
    public static final int TAB_LABEL_VISIBILITY_UNLABELED = 0;
    public static final int W = uh1.Widget_Design_TabLayout;
    public static final hc1 a0 = new hc1(16);
    public final int A;
    public int B;
    public int C;
    public boolean D;
    public boolean E;
    public int F;
    public int G;
    public boolean H;
    public a I;
    public final TimeInterpolator J;
    public BaseOnTabSelectedListener K;
    public final ArrayList L;
    public d M;
    public ValueAnimator N;
    public ViewPager O;
    public PagerAdapter P;
    public ys0 Q;
    public b R;
    public t02 S;
    public boolean T;
    public int U;
    public final gc1 V;
    public int a;
    public final ArrayList b;
    public Tab c;
    public final v02 d;
    public final int e;
    public final int f;
    public final int g;
    public final int h;
    public final int i;
    public final int j;
    public final int k;
    public ColorStateList l;
    public ColorStateList m;
    public ColorStateList n;
    public Drawable o;
    public int p;
    public final PorterDuff.Mode q;
    public final float r;
    public final float s;
    public final int t;
    public int u;
    public final int v;
    public final int w;
    public final int x;
    public final int y;
    public int z;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public interface BaseOnTabSelectedListener<T extends Tab> {
        void onTabReselected(T t);

        void onTabSelected(T t);

        void onTabUnselected(T t);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnTabSelectedListener extends BaseOnTabSelectedListener<Tab> {
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public final class TabView extends LinearLayout {
        public static final /* synthetic */ int l = 0;
        public Tab a;
        public TextView b;
        public ImageView c;
        public View d;
        public BadgeDrawable e;
        public View f;
        public TextView g;
        public ImageView h;
        public Drawable i;
        public int j;

        public TabView(Context context) {
            super(context);
            this.j = 2;
            g(context);
            ViewCompat.setPaddingRelative(this, TabLayout.this.e, TabLayout.this.f, TabLayout.this.g, TabLayout.this.h);
            setGravity(17);
            setOrientation(!TabLayout.this.D ? 1 : 0);
            setClickable(true);
            ViewCompat.setPointerIcon(this, PointerIconCompat.getSystemIcon(getContext(), PointerIconCompat.TYPE_HAND));
        }

        /* JADX INFO: Access modifiers changed from: private */
        public BadgeDrawable getBadge() {
            return this.e;
        }

        /* JADX INFO: Access modifiers changed from: private */
        public BadgeDrawable getOrCreateBadge() {
            if (this.e == null) {
                this.e = BadgeDrawable.create(getContext());
            }
            e();
            BadgeDrawable badgeDrawable = this.e;
            if (badgeDrawable != null) {
                return badgeDrawable;
            }
            my1.k("Unable to create badge");
            return null;
        }

        public final boolean c() {
            return this.e != null;
        }

        public final void d() {
            if (c()) {
                setClipChildren(true);
                setClipToPadding(true);
                ViewGroup viewGroup = (ViewGroup) getParent();
                if (viewGroup != null) {
                    viewGroup.setClipChildren(true);
                    viewGroup.setClipToPadding(true);
                }
                View view = this.d;
                if (view != null) {
                    BadgeDrawable badgeDrawable = this.e;
                    if (badgeDrawable != null) {
                        if (de.USE_COMPAT_PARENT || badgeDrawable.getCustomBadgeParent() != null) {
                            badgeDrawable.getCustomBadgeParent().setForeground(null);
                        } else {
                            view.getOverlay().remove(badgeDrawable);
                        }
                    }
                    this.d = null;
                }
            }
        }

        @Override // android.view.ViewGroup, android.view.View
        public final void drawableStateChanged() {
            super.drawableStateChanged();
            int[] drawableState = getDrawableState();
            Drawable drawable = this.i;
            if ((drawable == null || !drawable.isStateful()) ? false : this.i.setState(drawableState)) {
                invalidate();
                TabLayout.this.invalidate();
            }
        }

        public final void e() {
            Tab tab;
            Tab tab2;
            if (c()) {
                if (this.f != null) {
                    d();
                    return;
                }
                FrameLayout frameLayout = null;
                if (this.c != null && (tab2 = this.a) != null && tab2.getIcon() != null) {
                    View view = this.d;
                    ImageView imageView = this.c;
                    if (view == imageView) {
                        f(imageView);
                        return;
                    }
                    d();
                    ImageView imageView2 = this.c;
                    if (c() && imageView2 != null) {
                        setClipChildren(false);
                        setClipToPadding(false);
                        ViewGroup viewGroup = (ViewGroup) getParent();
                        if (viewGroup != null) {
                            viewGroup.setClipChildren(false);
                            viewGroup.setClipToPadding(false);
                        }
                        BadgeDrawable badgeDrawable = this.e;
                        if ((imageView2 == this.c || imageView2 == this.b) && de.USE_COMPAT_PARENT) {
                            frameLayout = (FrameLayout) imageView2.getParent();
                        }
                        de.a(badgeDrawable, imageView2, frameLayout);
                        this.d = imageView2;
                        return;
                    }
                    return;
                }
                if (this.b == null || (tab = this.a) == null || tab.getTabLabelVisibility() != 1) {
                    d();
                    return;
                }
                View view2 = this.d;
                TextView textView = this.b;
                if (view2 == textView) {
                    f(textView);
                    return;
                }
                d();
                TextView textView2 = this.b;
                if (c() && textView2 != null) {
                    setClipChildren(false);
                    setClipToPadding(false);
                    ViewGroup viewGroup2 = (ViewGroup) getParent();
                    if (viewGroup2 != null) {
                        viewGroup2.setClipChildren(false);
                        viewGroup2.setClipToPadding(false);
                    }
                    BadgeDrawable badgeDrawable2 = this.e;
                    if ((textView2 == this.c || textView2 == this.b) && de.USE_COMPAT_PARENT) {
                        frameLayout = (FrameLayout) textView2.getParent();
                    }
                    de.a(badgeDrawable2, textView2, frameLayout);
                    this.d = textView2;
                }
            }
        }

        public final void f(View view) {
            if (c() && view == this.d) {
                BadgeDrawable badgeDrawable = this.e;
                FrameLayout frameLayout = null;
                if ((view == this.c || view == this.b) && de.USE_COMPAT_PARENT) {
                    frameLayout = (FrameLayout) view.getParent();
                }
                Rect rect = new Rect();
                view.getDrawingRect(rect);
                badgeDrawable.setBounds(rect);
                badgeDrawable.updateBadgeCoordinates(view, frameLayout);
            }
        }

        public final void g(Context context) {
            TabLayout tabLayout = TabLayout.this;
            int i = tabLayout.t;
            if (i != 0) {
                Drawable drawable = AppCompatResources.getDrawable(context, i);
                this.i = drawable;
                if (drawable != null && drawable.isStateful()) {
                    this.i.setState(getDrawableState());
                }
            } else {
                this.i = null;
            }
            GradientDrawable gradientDrawable = new GradientDrawable();
            gradientDrawable.setColor(0);
            Drawable rippleDrawable = gradientDrawable;
            if (tabLayout.n != null) {
                GradientDrawable gradientDrawable2 = new GradientDrawable();
                gradientDrawable2.setCornerRadius(1.0E-5f);
                gradientDrawable2.setColor(-1);
                ColorStateList colorStateListA = bm1.a(tabLayout.n);
                boolean z = tabLayout.H;
                GradientDrawable gradientDrawable3 = gradientDrawable;
                if (z) {
                    gradientDrawable3 = null;
                }
                rippleDrawable = new RippleDrawable(colorStateListA, gradientDrawable3, z ? null : gradientDrawable2);
            }
            ViewCompat.setBackground(this, rippleDrawable);
            tabLayout.invalidate();
        }

        public int getContentHeight() {
            View[] viewArr = {this.b, this.c, this.f};
            int iMax = 0;
            int iMin = 0;
            boolean z = false;
            for (int i = 0; i < 3; i++) {
                View view = viewArr[i];
                if (view != null && view.getVisibility() == 0) {
                    iMin = z ? Math.min(iMin, view.getTop()) : view.getTop();
                    iMax = z ? Math.max(iMax, view.getBottom()) : view.getBottom();
                    z = true;
                }
            }
            return iMax - iMin;
        }

        public int getContentWidth() {
            View[] viewArr = {this.b, this.c, this.f};
            int iMax = 0;
            int iMin = 0;
            boolean z = false;
            for (int i = 0; i < 3; i++) {
                View view = viewArr[i];
                if (view != null && view.getVisibility() == 0) {
                    iMin = z ? Math.min(iMin, view.getLeft()) : view.getLeft();
                    iMax = z ? Math.max(iMax, view.getRight()) : view.getRight();
                    z = true;
                }
            }
            return iMax - iMin;
        }

        public Tab getTab() {
            return this.a;
        }

        public final void h() {
            int i;
            ViewGroup viewGroup;
            ViewGroup viewGroup2;
            ViewParent parent;
            Tab tab = this.a;
            View customView = tab != null ? tab.getCustomView() : null;
            if (customView != null) {
                ViewParent parent2 = customView.getParent();
                if (parent2 != this) {
                    if (parent2 != null) {
                        ((ViewGroup) parent2).removeView(customView);
                    }
                    View view = this.f;
                    if (view != null && (parent = view.getParent()) != null) {
                        ((ViewGroup) parent).removeView(this.f);
                    }
                    addView(customView);
                }
                this.f = customView;
                TextView textView = this.b;
                if (textView != null) {
                    textView.setVisibility(8);
                }
                ImageView imageView = this.c;
                if (imageView != null) {
                    imageView.setVisibility(8);
                    this.c.setImageDrawable(null);
                }
                TextView textView2 = (TextView) customView.findViewById(R.id.text1);
                this.g = textView2;
                if (textView2 != null) {
                    this.j = TextViewCompat.getMaxLines(textView2);
                }
                this.h = (ImageView) customView.findViewById(R.id.icon);
            } else {
                View view2 = this.f;
                if (view2 != null) {
                    removeView(view2);
                    this.f = null;
                }
                this.g = null;
                this.h = null;
            }
            if (this.f == null) {
                if (this.c == null) {
                    if (de.USE_COMPAT_PARENT) {
                        FrameLayout frameLayout = new FrameLayout(getContext());
                        frameLayout.setLayoutParams(new FrameLayout.LayoutParams(-2, -2));
                        addView(frameLayout, 0);
                        viewGroup2 = frameLayout;
                    } else {
                        viewGroup2 = this;
                    }
                    ImageView imageView2 = (ImageView) LayoutInflater.from(getContext()).inflate(hh1.design_layout_tab_icon, viewGroup2, false);
                    this.c = imageView2;
                    viewGroup2.addView(imageView2, 0);
                }
                if (this.b == null) {
                    if (de.USE_COMPAT_PARENT) {
                        FrameLayout frameLayout2 = new FrameLayout(getContext());
                        frameLayout2.setLayoutParams(new FrameLayout.LayoutParams(-2, -2));
                        addView(frameLayout2);
                        viewGroup = frameLayout2;
                    } else {
                        viewGroup = this;
                    }
                    TextView textView3 = (TextView) LayoutInflater.from(getContext()).inflate(hh1.design_layout_tab_text, viewGroup, false);
                    this.b = textView3;
                    viewGroup.addView(textView3);
                    this.j = TextViewCompat.getMaxLines(this.b);
                }
                TextView textView4 = this.b;
                TabLayout tabLayout = TabLayout.this;
                TextViewCompat.setTextAppearance(textView4, tabLayout.i);
                if (!isSelected() || (i = tabLayout.k) == -1) {
                    TextViewCompat.setTextAppearance(this.b, tabLayout.j);
                } else {
                    TextViewCompat.setTextAppearance(this.b, i);
                }
                ColorStateList colorStateList = tabLayout.l;
                if (colorStateList != null) {
                    this.b.setTextColor(colorStateList);
                }
                i(this.b, this.c, true);
                e();
                ImageView imageView3 = this.c;
                if (imageView3 != null) {
                    imageView3.addOnLayoutChangeListener(new c(this, imageView3));
                }
                TextView textView5 = this.b;
                if (textView5 != null) {
                    textView5.addOnLayoutChangeListener(new c(this, textView5));
                }
            } else {
                TextView textView6 = this.g;
                if (textView6 != null || this.h != null) {
                    i(textView6, this.h, false);
                }
            }
            if (tab == null || TextUtils.isEmpty(tab.d)) {
                return;
            }
            setContentDescription(tab.d);
        }

        /* JADX WARN: Code duplicated, block: B:28:0x005c  */
        public final void i(TextView textView, ImageView imageView, boolean z) {
            boolean z2;
            Tab tab = this.a;
            Drawable drawableMutate = (tab == null || tab.getIcon() == null) ? null : DrawableCompat.wrap(this.a.getIcon()).mutate();
            TabLayout tabLayout = TabLayout.this;
            if (drawableMutate != null) {
                DrawableCompat.setTintList(drawableMutate, tabLayout.m);
                PorterDuff.Mode mode = tabLayout.q;
                if (mode != null) {
                    DrawableCompat.setTintMode(drawableMutate, mode);
                }
            }
            Tab tab2 = this.a;
            CharSequence text = tab2 != null ? tab2.getText() : null;
            if (imageView != null) {
                if (drawableMutate != null) {
                    imageView.setImageDrawable(drawableMutate);
                    imageView.setVisibility(0);
                    setVisibility(0);
                } else {
                    imageView.setVisibility(8);
                    imageView.setImageDrawable(null);
                }
            }
            boolean zIsEmpty = TextUtils.isEmpty(text);
            if (textView != null) {
                if (!zIsEmpty) {
                    z2 = this.a.g == 1;
                }
                textView.setText(!zIsEmpty ? text : null);
                textView.setVisibility(z2 ? 0 : 8);
                if (!zIsEmpty) {
                    setVisibility(0);
                }
            } else {
                z2 = false;
            }
            if (z && imageView != null) {
                ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) imageView.getLayoutParams();
                int iC = (z2 && imageView.getVisibility() == 0) ? (int) vd2.c(getContext(), 8) : 0;
                if (tabLayout.D) {
                    if (iC != marginLayoutParams.getMarginEnd()) {
                        marginLayoutParams.setMarginEnd(iC);
                        marginLayoutParams.bottomMargin = 0;
                        imageView.setLayoutParams(marginLayoutParams);
                        imageView.requestLayout();
                    }
                } else if (iC != marginLayoutParams.bottomMargin) {
                    marginLayoutParams.bottomMargin = iC;
                    marginLayoutParams.setMarginEnd(0);
                    imageView.setLayoutParams(marginLayoutParams);
                    imageView.requestLayout();
                }
            }
            Tab tab3 = this.a;
            CharSequence charSequence = tab3 != null ? tab3.d : null;
            if (Build.VERSION.SDK_INT > 23) {
                if (zIsEmpty) {
                    text = charSequence;
                }
                TooltipCompat.setTooltipText(this, text);
            }
        }

        @Override // android.view.View
        public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
            super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
            AccessibilityNodeInfoCompat accessibilityNodeInfoCompatWrap = AccessibilityNodeInfoCompat.wrap(accessibilityNodeInfo);
            BadgeDrawable badgeDrawable = this.e;
            if (badgeDrawable != null && badgeDrawable.isVisible()) {
                accessibilityNodeInfoCompatWrap.setContentDescription(this.e.getContentDescription());
            }
            accessibilityNodeInfoCompatWrap.setCollectionItemInfo(AccessibilityNodeInfoCompat.CollectionItemInfoCompat.obtain(0, 1, this.a.getPosition(), 1, false, isSelected()));
            if (isSelected()) {
                accessibilityNodeInfoCompatWrap.setClickable(false);
                accessibilityNodeInfoCompatWrap.removeAction(AccessibilityNodeInfoCompat.AccessibilityActionCompat.ACTION_CLICK);
            }
            accessibilityNodeInfoCompatWrap.setRoleDescription(getResources().getString(qh1.item_view_role_description));
        }

        @Override // android.widget.LinearLayout, android.view.View
        public void onMeasure(int i, int i2) {
            int size = View.MeasureSpec.getSize(i);
            int mode = View.MeasureSpec.getMode(i);
            TabLayout tabLayout = TabLayout.this;
            int tabMaxWidth = tabLayout.getTabMaxWidth();
            if (tabMaxWidth > 0 && (mode == 0 || size > tabMaxWidth)) {
                i = View.MeasureSpec.makeMeasureSpec(tabLayout.u, Integer.MIN_VALUE);
            }
            super.onMeasure(i, i2);
            if (this.b != null) {
                float f = tabLayout.r;
                int i3 = this.j;
                ImageView imageView = this.c;
                if (imageView == null || imageView.getVisibility() != 0) {
                    TextView textView = this.b;
                    if (textView != null && textView.getLineCount() > 1) {
                        f = tabLayout.s;
                    }
                } else {
                    i3 = 1;
                }
                float textSize = this.b.getTextSize();
                int lineCount = this.b.getLineCount();
                int maxLines = TextViewCompat.getMaxLines(this.b);
                if (f != textSize || (maxLines >= 0 && i3 != maxLines)) {
                    if (tabLayout.C == 1 && f > textSize && lineCount == 1) {
                        Layout layout = this.b.getLayout();
                        if (layout == null) {
                            return;
                        }
                        if ((f / layout.getPaint().getTextSize()) * layout.getLineWidth(0) > (getMeasuredWidth() - getPaddingLeft()) - getPaddingRight()) {
                            return;
                        }
                    }
                    this.b.setTextSize(0, f);
                    this.b.setMaxLines(i3);
                    super.onMeasure(i, i2);
                }
            }
        }

        @Override // android.view.View
        public final boolean performClick() {
            boolean zPerformClick = super.performClick();
            if (this.a == null) {
                return zPerformClick;
            }
            if (!zPerformClick) {
                playSoundEffect(0);
            }
            this.a.select();
            return true;
        }

        @Override // android.view.View
        public void setSelected(boolean z) {
            isSelected();
            super.setSelected(z);
            TextView textView = this.b;
            if (textView != null) {
                textView.setSelected(z);
            }
            ImageView imageView = this.c;
            if (imageView != null) {
                imageView.setSelected(z);
            }
            View view = this.f;
            if (view != null) {
                view.setSelected(z);
            }
        }

        public void setTab(Tab tab) {
            if (tab != this.a) {
                this.a = tab;
                h();
                Tab tab2 = this.a;
                setSelected(tab2 != null && tab2.isSelected());
            }
        }
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public TabLayout(Context context, AttributeSet attributeSet, int i) {
        int resourceId;
        int i2 = W;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.a = -1;
        this.b = new ArrayList();
        this.k = -1;
        this.p = 0;
        this.u = Integer.MAX_VALUE;
        this.F = -1;
        this.L = new ArrayList();
        this.V = new gc1(12);
        Context context2 = getContext();
        setHorizontalScrollBarEnabled(false);
        v02 v02Var = new v02(this, context2);
        this.d = v02Var;
        super.addView(v02Var, 0, new FrameLayout.LayoutParams(-2, -1));
        int[] iArr = di1.TabLayout;
        int i3 = di1.TabLayout_tabTextAppearance;
        TypedArray typedArrayD = y12.d(context2, attributeSet, iArr, i, i2, i3);
        ColorStateList colorStateListD = u00.d(getBackground());
        if (colorStateListD != null) {
            MaterialShapeDrawable materialShapeDrawable = new MaterialShapeDrawable();
            materialShapeDrawable.setFillColor(colorStateListD);
            materialShapeDrawable.initializeElevationOverlay(context2);
            materialShapeDrawable.setElevation(ViewCompat.getElevation(this));
            ViewCompat.setBackground(this, materialShapeDrawable);
        }
        setSelectedTabIndicator(nx0.d(context2, typedArrayD, di1.TabLayout_tabIndicator));
        setSelectedTabIndicatorColor(typedArrayD.getColor(di1.TabLayout_tabIndicatorColor, 0));
        v02Var.setSelectedIndicatorHeight(typedArrayD.getDimensionPixelSize(di1.TabLayout_tabIndicatorHeight, -1));
        setSelectedTabIndicatorGravity(typedArrayD.getInt(di1.TabLayout_tabIndicatorGravity, 0));
        setTabIndicatorAnimationMode(typedArrayD.getInt(di1.TabLayout_tabIndicatorAnimationMode, 0));
        setTabIndicatorFullWidth(typedArrayD.getBoolean(di1.TabLayout_tabIndicatorFullWidth, true));
        int dimensionPixelSize = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabPadding, 0);
        this.h = dimensionPixelSize;
        this.g = dimensionPixelSize;
        this.f = dimensionPixelSize;
        this.e = dimensionPixelSize;
        this.e = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabPaddingStart, dimensionPixelSize);
        this.f = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabPaddingTop, dimensionPixelSize);
        this.g = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabPaddingEnd, dimensionPixelSize);
        this.h = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabPaddingBottom, dimensionPixelSize);
        if (bw0.b(context2, nf1.isMaterial3Theme, false)) {
            this.i = nf1.textAppearanceTitleSmall;
        } else {
            this.i = nf1.textAppearanceButton;
        }
        int resourceId2 = typedArrayD.getResourceId(i3, uh1.TextAppearance_Design_Tab);
        this.j = resourceId2;
        int[] iArr2 = ni1.TextAppearance;
        TypedArray typedArrayObtainStyledAttributes = context2.obtainStyledAttributes(resourceId2, iArr2);
        try {
            int i4 = ni1.TextAppearance_android_textSize;
            float dimensionPixelSize2 = typedArrayObtainStyledAttributes.getDimensionPixelSize(i4, 0);
            this.r = dimensionPixelSize2;
            int i5 = ni1.TextAppearance_android_textColor;
            this.l = nx0.b(context2, typedArrayObtainStyledAttributes, i5);
            typedArrayObtainStyledAttributes.recycle();
            int i6 = di1.TabLayout_tabSelectedTextAppearance;
            if (typedArrayD.hasValue(i6)) {
                resourceId = typedArrayD.getResourceId(i6, resourceId2);
                this.k = resourceId;
            } else {
                resourceId = -1;
            }
            if (resourceId != -1) {
                TypedArray typedArrayObtainStyledAttributes2 = context2.obtainStyledAttributes(resourceId, iArr2);
                try {
                    typedArrayObtainStyledAttributes2.getDimensionPixelSize(i4, (int) dimensionPixelSize2);
                    ColorStateList colorStateListB = nx0.b(context2, typedArrayObtainStyledAttributes2, i5);
                    if (colorStateListB != null) {
                        this.l = e(this.l.getDefaultColor(), colorStateListB.getColorForState(new int[]{R.attr.state_selected}, colorStateListB.getDefaultColor()));
                    }
                    typedArrayObtainStyledAttributes2.recycle();
                } catch (Throwable th) {
                    typedArrayObtainStyledAttributes2.recycle();
                    throw th;
                }
            }
            int i7 = di1.TabLayout_tabTextColor;
            if (typedArrayD.hasValue(i7)) {
                this.l = nx0.b(context2, typedArrayD, i7);
            }
            int i8 = di1.TabLayout_tabSelectedTextColor;
            if (typedArrayD.hasValue(i8)) {
                this.l = e(this.l.getDefaultColor(), typedArrayD.getColor(i8, 0));
            }
            this.m = nx0.b(context2, typedArrayD, di1.TabLayout_tabIconTint);
            this.q = vd2.g(typedArrayD.getInt(di1.TabLayout_tabIconTintMode, -1), null);
            this.n = nx0.b(context2, typedArrayD, di1.TabLayout_tabRippleColor);
            this.A = typedArrayD.getInt(di1.TabLayout_tabIndicatorAnimationDuration, dx0.DEFAULT_FADE_ANIM_DURATION);
            this.J = b43.v(context2, nf1.motionEasingEmphasizedInterpolator, k7.FAST_OUT_SLOW_IN_INTERPOLATOR);
            this.v = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabMinWidth, -1);
            this.w = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabMaxWidth, -1);
            this.t = typedArrayD.getResourceId(di1.TabLayout_tabBackground, 0);
            this.y = typedArrayD.getDimensionPixelSize(di1.TabLayout_tabContentStart, 0);
            this.C = typedArrayD.getInt(di1.TabLayout_tabMode, 1);
            this.z = typedArrayD.getInt(di1.TabLayout_tabGravity, 0);
            this.D = typedArrayD.getBoolean(di1.TabLayout_tabInlineLabel, false);
            this.H = typedArrayD.getBoolean(di1.TabLayout_tabUnboundedRipple, false);
            typedArrayD.recycle();
            Resources resources = getResources();
            this.s = resources.getDimensionPixelSize(ag1.design_tab_text_size_2line);
            this.x = resources.getDimensionPixelSize(ag1.design_tab_scrollable_min_width);
            c();
        } catch (Throwable th2) {
            typedArrayObtainStyledAttributes.recycle();
            throw th2;
        }
    }

    public static ColorStateList e(int i, int i2) {
        return new ColorStateList(new int[][]{HorizontalScrollView.SELECTED_STATE_SET, HorizontalScrollView.EMPTY_STATE_SET}, new int[]{i2, i});
    }

    private int getDefaultHeight() {
        ArrayList arrayList = this.b;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            Tab tab = (Tab) arrayList.get(i);
            if (tab != null && tab.getIcon() != null && !TextUtils.isEmpty(tab.getText())) {
                return !this.D ? 72 : 48;
            }
        }
        return 48;
    }

    private int getTabMinWidth() {
        int i = this.v;
        if (i != -1) {
            return i;
        }
        int i2 = this.C;
        if (i2 == 0 || i2 == 2) {
            return this.x;
        }
        return 0;
    }

    private int getTabScrollRange() {
        return Math.max(0, ((this.d.getWidth() - getWidth()) - getPaddingLeft()) - getPaddingRight());
    }

    private void setSelectedTabView(int i) {
        v02 v02Var = this.d;
        int childCount = v02Var.getChildCount();
        if (i < childCount) {
            int i2 = 0;
            while (i2 < childCount) {
                View childAt = v02Var.getChildAt(i2);
                if ((i2 != i || childAt.isSelected()) && (i2 == i || !childAt.isSelected())) {
                    childAt.setSelected(i2 == i);
                    childAt.setActivated(i2 == i);
                } else {
                    childAt.setSelected(i2 == i);
                    childAt.setActivated(i2 == i);
                    if (childAt instanceof TabView) {
                        ((TabView) childAt).h();
                    }
                }
                i2++;
            }
        }
    }

    private void setupWithViewPager(ViewPager viewPager, boolean z, boolean z2) {
        ViewPager viewPager2 = this.O;
        if (viewPager2 != null) {
            b bVar = this.R;
            if (bVar != null) {
                viewPager2.removeOnPageChangeListener(bVar);
            }
            t02 t02Var = this.S;
            if (t02Var != null) {
                this.O.removeOnAdapterChangeListener(t02Var);
            }
        }
        BaseOnTabSelectedListener baseOnTabSelectedListener = this.M;
        if (baseOnTabSelectedListener != null) {
            removeOnTabSelectedListener(baseOnTabSelectedListener);
            this.M = null;
        }
        if (viewPager != null) {
            this.O = viewPager;
            b bVar2 = this.R;
            if (bVar2 == null) {
                bVar2 = new b(this);
                this.R = bVar2;
            }
            bVar2.c = 0;
            bVar2.b = 0;
            viewPager.addOnPageChangeListener(bVar2);
            d dVar = new d(viewPager);
            this.M = dVar;
            addOnTabSelectedListener((BaseOnTabSelectedListener) dVar);
            PagerAdapter adapter = viewPager.getAdapter();
            if (adapter != null) {
                setPagerAdapter(adapter, z);
            }
            t02 t02Var2 = this.S;
            if (t02Var2 == null) {
                t02Var2 = new t02(this);
                this.S = t02Var2;
            }
            t02Var2.a = z;
            viewPager.addOnAdapterChangeListener(t02Var2);
            setScrollPosition(viewPager.getCurrentItem(), qf.HUE_RED, true);
        } else {
            this.O = null;
            setPagerAdapter(null, false);
        }
        this.T = z2;
    }

    public final void a(View view) {
        if (!(view instanceof s02)) {
            jj1.h("Only TabItem instances can be added to TabLayout");
            return;
        }
        s02 s02Var = (s02) view;
        Tab tabNewTab = newTab();
        CharSequence charSequence = s02Var.text;
        if (charSequence != null) {
            tabNewTab.setText(charSequence);
        }
        Drawable drawable = s02Var.icon;
        if (drawable != null) {
            tabNewTab.setIcon(drawable);
        }
        int i = s02Var.customLayout;
        if (i != 0) {
            tabNewTab.setCustomView(i);
        }
        if (!TextUtils.isEmpty(s02Var.getContentDescription())) {
            tabNewTab.setContentDescription(s02Var.getContentDescription());
        }
        addTab(tabNewTab);
    }

    @Deprecated
    public void addOnTabSelectedListener(BaseOnTabSelectedListener baseOnTabSelectedListener) {
        ArrayList arrayList = this.L;
        if (arrayList.contains(baseOnTabSelectedListener)) {
            return;
        }
        arrayList.add(baseOnTabSelectedListener);
    }

    public void addTab(Tab tab, int i, boolean z) {
        if (tab.parent != this) {
            jj1.h("Tab belongs to a different TabLayout.");
            return;
        }
        tab.e = i;
        ArrayList arrayList = this.b;
        arrayList.add(i, tab);
        int size = arrayList.size();
        int i2 = -1;
        for (int i3 = i + 1; i3 < size; i3++) {
            if (((Tab) arrayList.get(i3)).getPosition() == this.a) {
                i2 = i3;
            }
            ((Tab) arrayList.get(i3)).e = i3;
        }
        this.a = i2;
        TabView tabView = tab.view;
        tabView.setSelected(false);
        tabView.setActivated(false);
        int position = tab.getPosition();
        LinearLayout.LayoutParams layoutParams = new LinearLayout.LayoutParams(-2, -1);
        if (this.C == 1 && this.z == 0) {
            layoutParams.width = 0;
            layoutParams.weight = 1.0f;
        } else {
            layoutParams.width = -2;
            layoutParams.weight = qf.HUE_RED;
        }
        this.d.addView(tabView, position, layoutParams);
        if (z) {
            tab.select();
        }
    }

    @Override // android.widget.HorizontalScrollView, android.view.ViewGroup
    public final void addView(View view) {
        a(view);
    }

    public final void b(int i) {
        if (i == -1) {
            return;
        }
        if (getWindowToken() != null && ViewCompat.isLaidOut(this)) {
            v02 v02Var = this.d;
            int childCount = v02Var.getChildCount();
            for (int i2 = 0; i2 < childCount; i2++) {
                if (v02Var.getChildAt(i2).getWidth() > 0) {
                }
            }
            int scrollX = getScrollX();
            int iD = d(i, qf.HUE_RED);
            if (scrollX != iD) {
                f();
                this.N.setIntValues(scrollX, iD);
                this.N.start();
            }
            ValueAnimator valueAnimator = v02Var.a;
            if (valueAnimator != null && valueAnimator.isRunning() && v02Var.b.a != i) {
                v02Var.a.cancel();
            }
            v02Var.c(i, this.A, true);
            return;
        }
        setScrollPosition(i, qf.HUE_RED, true);
    }

    public final void c() {
        int i = this.C;
        int iMax = (i == 0 || i == 2) ? Math.max(0, this.y - this.e) : 0;
        v02 v02Var = this.d;
        ViewCompat.setPaddingRelative(v02Var, iMax, 0, 0, 0);
        int i2 = this.C;
        if (i2 == 0) {
            int i3 = this.z;
            if (i3 == 0) {
                Log.w("TabLayout", "MODE_SCROLLABLE + GRAVITY_FILL is not supported, GRAVITY_START will be used instead");
            } else if (i3 == 1) {
                v02Var.setGravity(1);
            } else if (i3 == 2) {
            }
            v02Var.setGravity(8388611);
        } else if (i2 == 1 || i2 == 2) {
            if (this.z == 2) {
                Log.w("TabLayout", "GRAVITY_START is not supported with the current tab mode, GRAVITY_CENTER will be used instead");
            }
            v02Var.setGravity(1);
        }
        i(true);
    }

    public void clearOnTabSelectedListeners() {
        this.L.clear();
    }

    public Tab createTabFromPool() {
        Tab tab = (Tab) a0.b();
        return tab == null ? new Tab() : tab;
    }

    public final int d(int i, float f) {
        v02 v02Var;
        View childAt;
        int i2 = this.C;
        if ((i2 != 0 && i2 != 2) || (childAt = (v02Var = this.d).getChildAt(i)) == null) {
            return 0;
        }
        int i3 = i + 1;
        View childAt2 = i3 < v02Var.getChildCount() ? v02Var.getChildAt(i3) : null;
        int width = childAt.getWidth();
        int width2 = childAt2 != null ? childAt2.getWidth() : 0;
        int left = ((width / 2) + childAt.getLeft()) - (getWidth() / 2);
        int i4 = (int) ((width + width2) * 0.5f * f);
        return ViewCompat.getLayoutDirection(this) == 0 ? left + i4 : left - i4;
    }

    public final void f() {
        if (this.N == null) {
            ValueAnimator valueAnimator = new ValueAnimator();
            this.N = valueAnimator;
            valueAnimator.setInterpolator(this.J);
            this.N.setDuration(this.A);
            this.N.addUpdateListener(new xe(this, (byte) 5));
        }
    }

    public final void g() {
        int currentItem;
        removeAllTabs();
        PagerAdapter pagerAdapter = this.P;
        if (pagerAdapter != null) {
            int count = pagerAdapter.getCount();
            for (int i = 0; i < count; i++) {
                addTab(newTab().setText(this.P.getPageTitle(i)), false);
            }
            ViewPager viewPager = this.O;
            if (viewPager == null || count <= 0 || (currentItem = viewPager.getCurrentItem()) == getSelectedTabPosition() || currentItem >= getTabCount()) {
                return;
            }
            selectTab(getTabAt(currentItem));
        }
    }

    @Override // android.widget.FrameLayout, android.view.ViewGroup
    public final ViewGroup.LayoutParams generateLayoutParams(AttributeSet attributeSet) {
        return generateDefaultLayoutParams();
    }

    public int getSelectedTabPosition() {
        Tab tab = this.c;
        if (tab != null) {
            return tab.getPosition();
        }
        return -1;
    }

    public Tab getTabAt(int i) {
        if (i < 0 || i >= getTabCount()) {
            return null;
        }
        return (Tab) this.b.get(i);
    }

    public int getTabCount() {
        return this.b.size();
    }

    public int getTabGravity() {
        return this.z;
    }

    public ColorStateList getTabIconTint() {
        return this.m;
    }

    public int getTabIndicatorAnimationMode() {
        return this.G;
    }

    public int getTabIndicatorGravity() {
        return this.B;
    }

    public int getTabMaxWidth() {
        return this.u;
    }

    public int getTabMode() {
        return this.C;
    }

    public ColorStateList getTabRippleColor() {
        return this.n;
    }

    public Drawable getTabSelectedIndicator() {
        return this.o;
    }

    public ColorStateList getTabTextColors() {
        return this.l;
    }

    public final void h(int i) {
        v02 v02Var = this.d;
        TabView tabView = (TabView) v02Var.getChildAt(i);
        v02Var.removeViewAt(i);
        if (tabView != null) {
            tabView.setTab(null);
            tabView.setSelected(false);
            this.V.a(tabView);
        }
        requestLayout();
    }

    public boolean hasUnboundedRipple() {
        return this.H;
    }

    public final void i(boolean z) {
        int i = 0;
        while (true) {
            v02 v02Var = this.d;
            if (i >= v02Var.getChildCount()) {
                return;
            }
            View childAt = v02Var.getChildAt(i);
            childAt.setMinimumWidth(getTabMinWidth());
            LinearLayout.LayoutParams layoutParams = (LinearLayout.LayoutParams) childAt.getLayoutParams();
            if (this.C == 1 && this.z == 0) {
                layoutParams.width = 0;
                layoutParams.weight = 1.0f;
            } else {
                layoutParams.width = -2;
                layoutParams.weight = qf.HUE_RED;
            }
            if (z) {
                childAt.requestLayout();
            }
            i++;
        }
    }

    public boolean isInlineLabel() {
        return this.D;
    }

    public boolean isTabIndicatorFullWidth() {
        return this.E;
    }

    public Tab newTab() {
        Tab tabCreateTabFromPool = createTabFromPool();
        tabCreateTabFromPool.parent = this;
        gc1 gc1Var = this.V;
        TabView tabView = gc1Var != null ? (TabView) gc1Var.b() : null;
        if (tabView == null) {
            tabView = new TabView(getContext());
        }
        tabView.setTab(tabCreateTabFromPool);
        tabView.setFocusable(true);
        tabView.setMinimumWidth(getTabMinWidth());
        if (TextUtils.isEmpty(tabCreateTabFromPool.d)) {
            tabView.setContentDescription(tabCreateTabFromPool.c);
        } else {
            tabView.setContentDescription(tabCreateTabFromPool.d);
        }
        tabCreateTabFromPool.view = tabView;
        int i = tabCreateTabFromPool.h;
        if (i != -1) {
            tabView.setId(i);
        }
        return tabCreateTabFromPool;
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        e03.y(this);
        if (this.O == null) {
            ViewParent parent = getParent();
            if (parent instanceof ViewPager) {
                setupWithViewPager((ViewPager) parent, true, true);
            }
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onDetachedFromWindow() {
        super.onDetachedFromWindow();
        if (this.T) {
            setupWithViewPager(null);
            this.T = false;
        }
    }

    @Override // android.view.View
    public final void onDraw(Canvas canvas) {
        int i = 0;
        while (true) {
            v02 v02Var = this.d;
            if (i >= v02Var.getChildCount()) {
                super.onDraw(canvas);
                return;
            }
            View childAt = v02Var.getChildAt(i);
            if (childAt instanceof TabView) {
                TabView tabView = (TabView) childAt;
                int i2 = TabView.l;
                Drawable drawable = tabView.i;
                if (drawable != null) {
                    drawable.setBounds(tabView.getLeft(), tabView.getTop(), tabView.getRight(), tabView.getBottom());
                    tabView.i.draw(canvas);
                }
            }
            i++;
        }
    }

    @Override // android.view.View
    public final void onInitializeAccessibilityNodeInfo(AccessibilityNodeInfo accessibilityNodeInfo) {
        super.onInitializeAccessibilityNodeInfo(accessibilityNodeInfo);
        AccessibilityNodeInfoCompat.wrap(accessibilityNodeInfo).setCollectionInfo(AccessibilityNodeInfoCompat.CollectionInfoCompat.obtain(1, getTabCount(), false, 1));
    }

    @Override // android.widget.HorizontalScrollView, android.view.ViewGroup
    public final boolean onInterceptTouchEvent(MotionEvent motionEvent) {
        return (getTabMode() == 0 || getTabMode() == 2) && super.onInterceptTouchEvent(motionEvent);
    }

    /* JADX WARN: Code duplicated, block: B:36:? A[RETURN, SYNTHETIC] */
    @Override // android.widget.HorizontalScrollView, android.widget.FrameLayout, android.view.View
    public final void onMeasure(int i, int i2) {
        int iRound = Math.round(vd2.c(getContext(), getDefaultHeight()));
        int mode = View.MeasureSpec.getMode(i2);
        if (mode != Integer.MIN_VALUE) {
            if (mode == 0) {
                i2 = View.MeasureSpec.makeMeasureSpec(getPaddingBottom() + getPaddingTop() + iRound, BasicMeasure.EXACTLY);
            }
        } else if (getChildCount() == 1 && View.MeasureSpec.getSize(i2) >= iRound) {
            getChildAt(0).setMinimumHeight(iRound);
        }
        int size = View.MeasureSpec.getSize(i);
        if (View.MeasureSpec.getMode(i) != 0) {
            int iC = this.w;
            if (iC <= 0) {
                iC = (int) (size - vd2.c(getContext(), 56));
            }
            this.u = iC;
        }
        super.onMeasure(i, i2);
        if (getChildCount() == 1) {
            View childAt = getChildAt(0);
            int i3 = this.C;
            if (i3 == 0) {
                if (childAt.getMeasuredWidth() >= getMeasuredWidth()) {
                    return;
                }
            } else if (i3 != 1) {
                if (i3 != 2) {
                    return;
                }
                if (childAt.getMeasuredWidth() >= getMeasuredWidth()) {
                    return;
                }
            } else if (childAt.getMeasuredWidth() == getMeasuredWidth()) {
                return;
            }
            childAt.measure(View.MeasureSpec.makeMeasureSpec(getMeasuredWidth(), BasicMeasure.EXACTLY), ViewGroup.getChildMeasureSpec(i2, getPaddingBottom() + getPaddingTop(), childAt.getLayoutParams().height));
        }
    }

    @Override // android.widget.HorizontalScrollView, android.view.View
    public final boolean onTouchEvent(MotionEvent motionEvent) {
        if (motionEvent.getActionMasked() != 8 || getTabMode() == 0 || getTabMode() == 2) {
            return super.onTouchEvent(motionEvent);
        }
        return false;
    }

    public boolean releaseFromTabPool(Tab tab) {
        return a0.a(tab);
    }

    public void removeAllTabs() {
        for (int childCount = this.d.getChildCount() - 1; childCount >= 0; childCount--) {
            h(childCount);
        }
        Iterator it = this.b.iterator();
        while (it.hasNext()) {
            Tab tab = (Tab) it.next();
            it.remove();
            tab.parent = null;
            tab.view = null;
            tab.a = null;
            tab.b = null;
            tab.h = -1;
            tab.c = null;
            tab.d = null;
            tab.e = -1;
            tab.f = null;
            releaseFromTabPool(tab);
        }
        this.c = null;
    }

    @Deprecated
    public void removeOnTabSelectedListener(BaseOnTabSelectedListener baseOnTabSelectedListener) {
        this.L.remove(baseOnTabSelectedListener);
    }

    public void removeTab(Tab tab) {
        if (tab.parent == this) {
            removeTabAt(tab.getPosition());
        } else {
            jj1.h("Tab does not belong to this TabLayout.");
        }
    }

    public void removeTabAt(int i) {
        Tab tab = this.c;
        int position = tab != null ? tab.getPosition() : 0;
        h(i);
        ArrayList arrayList = this.b;
        Tab tab2 = (Tab) arrayList.remove(i);
        int i2 = -1;
        if (tab2 != null) {
            tab2.parent = null;
            tab2.view = null;
            tab2.a = null;
            tab2.b = null;
            tab2.h = -1;
            tab2.c = null;
            tab2.d = null;
            tab2.e = -1;
            tab2.f = null;
            releaseFromTabPool(tab2);
        }
        int size = arrayList.size();
        for (int i3 = i; i3 < size; i3++) {
            if (((Tab) arrayList.get(i3)).getPosition() == this.a) {
                i2 = i3;
            }
            ((Tab) arrayList.get(i3)).e = i3;
        }
        this.a = i2;
        if (position == i) {
            selectTab(arrayList.isEmpty() ? null : (Tab) arrayList.get(Math.max(0, i - 1)));
        }
    }

    public void selectTab(Tab tab, boolean z) {
        Tab tab2 = this.c;
        ArrayList arrayList = this.L;
        if (tab2 == tab) {
            if (tab2 != null) {
                for (int size = arrayList.size() - 1; size >= 0; size--) {
                    ((BaseOnTabSelectedListener) arrayList.get(size)).onTabReselected(tab);
                }
                b(tab.getPosition());
                return;
            }
            return;
        }
        int position = tab != null ? tab.getPosition() : -1;
        if (z) {
            if ((tab2 == null || tab2.getPosition() == -1) && position != -1) {
                setScrollPosition(position, qf.HUE_RED, true);
            } else {
                b(position);
            }
            if (position != -1) {
                setSelectedTabView(position);
            }
        }
        this.c = tab;
        if (tab2 != null && tab2.parent != null) {
            for (int size2 = arrayList.size() - 1; size2 >= 0; size2--) {
                ((BaseOnTabSelectedListener) arrayList.get(size2)).onTabUnselected(tab2);
            }
        }
        if (tab != null) {
            for (int size3 = arrayList.size() - 1; size3 >= 0; size3--) {
                ((BaseOnTabSelectedListener) arrayList.get(size3)).onTabSelected(tab);
            }
        }
    }

    @Override // android.view.View
    public void setElevation(float f) {
        super.setElevation(f);
        e03.w(this, f);
    }

    public void setInlineLabel(boolean z) {
        if (this.D == z) {
            return;
        }
        this.D = z;
        int i = 0;
        while (true) {
            v02 v02Var = this.d;
            if (i >= v02Var.getChildCount()) {
                c();
                return;
            }
            View childAt = v02Var.getChildAt(i);
            if (childAt instanceof TabView) {
                TabView tabView = (TabView) childAt;
                tabView.setOrientation(!TabLayout.this.D ? 1 : 0);
                TextView textView = tabView.g;
                if (textView == null && tabView.h == null) {
                    tabView.i(tabView.b, tabView.c, true);
                } else {
                    tabView.i(textView, tabView.h, false);
                }
            }
            i++;
        }
    }

    public void setInlineLabelResource(int i) {
        setInlineLabel(getResources().getBoolean(i));
    }

    @Deprecated
    public void setOnTabSelectedListener(BaseOnTabSelectedListener baseOnTabSelectedListener) {
        BaseOnTabSelectedListener baseOnTabSelectedListener2 = this.K;
        if (baseOnTabSelectedListener2 != null) {
            removeOnTabSelectedListener(baseOnTabSelectedListener2);
        }
        this.K = baseOnTabSelectedListener;
        if (baseOnTabSelectedListener != null) {
            addOnTabSelectedListener(baseOnTabSelectedListener);
        }
    }

    public void setPagerAdapter(PagerAdapter pagerAdapter, boolean z) {
        ys0 ys0Var;
        PagerAdapter pagerAdapter2 = this.P;
        if (pagerAdapter2 != null && (ys0Var = this.Q) != null) {
            pagerAdapter2.unregisterDataSetObserver(ys0Var);
        }
        this.P = pagerAdapter;
        if (z && pagerAdapter != null) {
            ys0 ys0Var2 = this.Q;
            if (ys0Var2 == null) {
                ys0Var2 = new ys0(this, (byte) 1);
                this.Q = ys0Var2;
            }
            pagerAdapter.registerDataSetObserver(ys0Var2);
        }
        g();
    }

    public void setScrollAnimatorListener(Animator.AnimatorListener animatorListener) {
        f();
        this.N.addListener(animatorListener);
    }

    public void setScrollPosition(int i, float f, boolean z, boolean z2, boolean z3) {
        int iRound = Math.round(i + f);
        if (iRound >= 0) {
            v02 v02Var = this.d;
            if (iRound >= v02Var.getChildCount()) {
                return;
            }
            if (z2) {
                v02Var.setIndicatorPositionFromTabPosition(i, f);
            }
            ValueAnimator valueAnimator = this.N;
            if (valueAnimator != null && valueAnimator.isRunning()) {
                this.N.cancel();
            }
            int iD = d(i, f);
            int scrollX = getScrollX();
            boolean z4 = (i < getSelectedTabPosition() && iD >= scrollX) || (i > getSelectedTabPosition() && iD <= scrollX) || i == getSelectedTabPosition();
            if (ViewCompat.getLayoutDirection(this) == 1) {
                z4 = (i < getSelectedTabPosition() && iD <= scrollX) || (i > getSelectedTabPosition() && iD >= scrollX) || i == getSelectedTabPosition();
            }
            if (z4 || this.U == 1 || z3) {
                if (i < 0) {
                    iD = 0;
                }
                scrollTo(iD, 0);
            }
            if (z) {
                setSelectedTabView(iRound);
            }
        }
    }

    public void setSelectedTabIndicator(Drawable drawable) {
        if (drawable == null) {
            drawable = new GradientDrawable();
        }
        Drawable drawableMutate = DrawableCompat.wrap(drawable).mutate();
        this.o = drawableMutate;
        int i = this.p;
        if (i != 0) {
            DrawableCompat.setTint(drawableMutate, i);
        } else {
            DrawableCompat.setTintList(drawableMutate, null);
        }
        int intrinsicHeight = this.F;
        if (intrinsicHeight == -1) {
            intrinsicHeight = this.o.getIntrinsicHeight();
        }
        this.d.setSelectedIndicatorHeight(intrinsicHeight);
    }

    public void setSelectedTabIndicatorColor(int i) {
        this.p = i;
        Drawable drawable = this.o;
        if (i != 0) {
            DrawableCompat.setTint(drawable, i);
        } else {
            DrawableCompat.setTintList(drawable, null);
        }
        i(false);
    }

    public void setSelectedTabIndicatorGravity(int i) {
        if (this.B != i) {
            this.B = i;
            ViewCompat.postInvalidateOnAnimation(this.d);
        }
    }

    @Deprecated
    public void setSelectedTabIndicatorHeight(int i) {
        this.F = i;
        this.d.setSelectedIndicatorHeight(i);
    }

    public void setTabGravity(int i) {
        if (this.z != i) {
            this.z = i;
            c();
        }
    }

    public void setTabIconTint(ColorStateList colorStateList) {
        if (this.m != colorStateList) {
            this.m = colorStateList;
            ArrayList arrayList = this.b;
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                ((Tab) arrayList.get(i)).a();
            }
        }
    }

    public void setTabIconTintResource(int i) {
        setTabIconTint(AppCompatResources.getColorStateList(getContext(), i));
    }

    public void setTabIndicatorAnimationMode(int i) {
        this.G = i;
        if (i == 0) {
            this.I = new a();
            return;
        }
        byte b = 1;
        if (i == 1) {
            this.I = new g30((byte) 0);
        } else {
            if (i == 2) {
                this.I = new g30(b);
                return;
            }
            throw new IllegalArgumentException(i + " is not a valid TabIndicatorAnimationMode");
        }
    }

    public void setTabIndicatorFullWidth(boolean z) {
        this.E = z;
        int i = v02.c;
        v02 v02Var = this.d;
        v02Var.a(v02Var.b.getSelectedTabPosition());
        ViewCompat.postInvalidateOnAnimation(v02Var);
    }

    public void setTabMode(int i) {
        if (i != this.C) {
            this.C = i;
            c();
        }
    }

    public void setTabRippleColor(ColorStateList colorStateList) {
        if (this.n == colorStateList) {
            return;
        }
        this.n = colorStateList;
        int i = 0;
        while (true) {
            v02 v02Var = this.d;
            if (i >= v02Var.getChildCount()) {
                return;
            }
            View childAt = v02Var.getChildAt(i);
            if (childAt instanceof TabView) {
                Context context = getContext();
                int i2 = TabView.l;
                ((TabView) childAt).g(context);
            }
            i++;
        }
    }

    public void setTabRippleColorResource(int i) {
        setTabRippleColor(AppCompatResources.getColorStateList(getContext(), i));
    }

    public void setTabTextColors(ColorStateList colorStateList) {
        if (this.l != colorStateList) {
            this.l = colorStateList;
            ArrayList arrayList = this.b;
            int size = arrayList.size();
            for (int i = 0; i < size; i++) {
                ((Tab) arrayList.get(i)).a();
            }
        }
    }

    @Deprecated
    public void setTabsFromPagerAdapter(PagerAdapter pagerAdapter) {
        setPagerAdapter(pagerAdapter, false);
    }

    public void setUnboundedRipple(boolean z) {
        if (this.H == z) {
            return;
        }
        this.H = z;
        int i = 0;
        while (true) {
            v02 v02Var = this.d;
            if (i >= v02Var.getChildCount()) {
                return;
            }
            View childAt = v02Var.getChildAt(i);
            if (childAt instanceof TabView) {
                Context context = getContext();
                int i2 = TabView.l;
                ((TabView) childAt).g(context);
            }
            i++;
        }
    }

    public void setUnboundedRippleResource(int i) {
        setUnboundedRipple(getResources().getBoolean(i));
    }

    @Override // android.widget.HorizontalScrollView, android.widget.FrameLayout, android.view.ViewGroup
    public final boolean shouldDelayChildPressedState() {
        return getTabScrollRange() > 0;
    }

    @Override // android.widget.HorizontalScrollView, android.view.ViewGroup
    public final void addView(View view, int i) {
        a(view);
    }

    @Override // android.widget.HorizontalScrollView, android.view.ViewGroup, android.view.ViewManager
    public final void addView(View view, ViewGroup.LayoutParams layoutParams) {
        a(view);
    }

    @Override // android.widget.FrameLayout, android.view.ViewGroup
    public final FrameLayout.LayoutParams generateLayoutParams(AttributeSet attributeSet) {
        return generateDefaultLayoutParams();
    }

    @Override // android.widget.HorizontalScrollView, android.view.ViewGroup
    public final void addView(View view, int i, ViewGroup.LayoutParams layoutParams) {
        a(view);
    }

    public void removeOnTabSelectedListener(OnTabSelectedListener onTabSelectedListener) {
        removeOnTabSelectedListener((BaseOnTabSelectedListener) onTabSelectedListener);
    }

    public void addOnTabSelectedListener(OnTabSelectedListener onTabSelectedListener) {
        addOnTabSelectedListener((BaseOnTabSelectedListener) onTabSelectedListener);
    }

    @Deprecated
    public void setOnTabSelectedListener(OnTabSelectedListener onTabSelectedListener) {
        setOnTabSelectedListener((BaseOnTabSelectedListener) onTabSelectedListener);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Tab {
        public static final int INVALID_POSITION = -1;
        public Object a;
        public Drawable b;
        public CharSequence c;
        public CharSequence d;
        public View f;
        public TabLayout parent;
        public TabView view;
        public int e = -1;
        public int g = 1;
        public int h = -1;

        public final void a() {
            TabView tabView = this.view;
            if (tabView != null) {
                tabView.h();
                Tab tab = tabView.a;
                tabView.setSelected(tab != null && tab.isSelected());
            }
        }

        public BadgeDrawable getBadge() {
            return this.view.getBadge();
        }

        public CharSequence getContentDescription() {
            TabView tabView = this.view;
            if (tabView == null) {
                return null;
            }
            return tabView.getContentDescription();
        }

        public View getCustomView() {
            return this.f;
        }

        public Drawable getIcon() {
            return this.b;
        }

        public int getId() {
            return this.h;
        }

        public BadgeDrawable getOrCreateBadge() {
            return this.view.getOrCreateBadge();
        }

        public int getPosition() {
            return this.e;
        }

        public int getTabLabelVisibility() {
            return this.g;
        }

        public Object getTag() {
            return this.a;
        }

        public CharSequence getText() {
            return this.c;
        }

        public boolean isSelected() {
            TabLayout tabLayout = this.parent;
            if (tabLayout != null) {
                int selectedTabPosition = tabLayout.getSelectedTabPosition();
                return selectedTabPosition != -1 && selectedTabPosition == this.e;
            }
            jj1.h("Tab not attached to a TabLayout");
            return false;
        }

        public void removeBadge() {
            TabView tabView = this.view;
            int i = TabView.l;
            if (tabView.d != null) {
                tabView.d();
            }
            tabView.e = null;
        }

        public void select() {
            TabLayout tabLayout = this.parent;
            if (tabLayout != null) {
                tabLayout.selectTab(this);
            } else {
                jj1.h("Tab not attached to a TabLayout");
            }
        }

        public Tab setContentDescription(int i) {
            TabLayout tabLayout = this.parent;
            if (tabLayout != null) {
                return setContentDescription(tabLayout.getResources().getText(i));
            }
            jj1.h("Tab not attached to a TabLayout");
            return null;
        }

        public Tab setCustomView(int i) {
            return setCustomView(LayoutInflater.from(this.view.getContext()).inflate(i, (ViewGroup) this.view, false));
        }

        public Tab setIcon(Drawable drawable) {
            this.b = drawable;
            TabLayout tabLayout = this.parent;
            if (tabLayout.z == 1 || tabLayout.C == 2) {
                tabLayout.i(true);
            }
            a();
            if (de.USE_COMPAT_PARENT) {
                TabView tabView = this.view;
                int i = TabView.l;
                if (tabView.c() && this.view.e.isVisible()) {
                    this.view.invalidate();
                }
            }
            return this;
        }

        public Tab setId(int i) {
            this.h = i;
            TabView tabView = this.view;
            if (tabView != null) {
                tabView.setId(i);
            }
            return this;
        }

        public Tab setTabLabelVisibility(int i) {
            this.g = i;
            TabLayout tabLayout = this.parent;
            if (tabLayout.z == 1 || tabLayout.C == 2) {
                tabLayout.i(true);
            }
            a();
            if (de.USE_COMPAT_PARENT) {
                TabView tabView = this.view;
                int i2 = TabView.l;
                if (tabView.c() && this.view.e.isVisible()) {
                    this.view.invalidate();
                }
            }
            return this;
        }

        public Tab setTag(Object obj) {
            this.a = obj;
            return this;
        }

        public Tab setText(CharSequence charSequence) {
            if (TextUtils.isEmpty(this.d) && !TextUtils.isEmpty(charSequence)) {
                this.view.setContentDescription(charSequence);
            }
            this.c = charSequence;
            a();
            return this;
        }

        public Tab setCustomView(View view) {
            this.f = view;
            a();
            return this;
        }

        public Tab setContentDescription(CharSequence charSequence) {
            this.d = charSequence;
            a();
            return this;
        }

        public Tab setText(int i) {
            TabLayout tabLayout = this.parent;
            if (tabLayout != null) {
                return setText(tabLayout.getResources().getText(i));
            }
            jj1.h("Tab not attached to a TabLayout");
            return null;
        }

        public Tab setIcon(int i) {
            TabLayout tabLayout = this.parent;
            if (tabLayout != null) {
                return setIcon(AppCompatResources.getDrawable(tabLayout.getContext(), i));
            }
            jj1.h("Tab not attached to a TabLayout");
            return null;
        }
    }

    public void setTabTextColors(int i, int i2) {
        setTabTextColors(e(i, i2));
    }

    public void setSelectedTabIndicator(int i) {
        if (i != 0) {
            setSelectedTabIndicator(AppCompatResources.getDrawable(getContext(), i));
        } else {
            setSelectedTabIndicator((Drawable) null);
        }
    }

    public void addTab(Tab tab, int i) {
        addTab(tab, i, this.b.isEmpty());
    }

    public void addTab(Tab tab, boolean z) {
        addTab(tab, this.b.size(), z);
    }

    public void setupWithViewPager(ViewPager viewPager, boolean z) {
        setupWithViewPager(viewPager, z, false);
    }

    public void addTab(Tab tab) {
        addTab(tab, this.b.isEmpty());
    }

    public void setupWithViewPager(ViewPager viewPager) {
        setupWithViewPager(viewPager, true);
    }

    public void selectTab(Tab tab) {
        selectTab(tab, true);
    }

    public void setScrollPosition(int i, float f, boolean z, boolean z2) {
        setScrollPosition(i, f, z, z2, true);
    }

    public void setScrollPosition(int i, float f, boolean z) {
        setScrollPosition(i, f, z, true);
    }

    public TabLayout(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.tabStyle);
    }

    public TabLayout(Context context) {
        this(context, null);
    }
}
