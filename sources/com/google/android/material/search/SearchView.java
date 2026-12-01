package com.google.android.material.search;

import android.animation.AnimatorSet;
import android.app.Activity;
import android.content.Context;
import android.content.ContextWrapper;
import android.content.res.TypedArray;
import android.graphics.drawable.Drawable;
import android.os.Build;
import android.os.Parcelable;
import android.text.Editable;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.view.LayoutInflater;
import android.view.Menu;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.EditText;
import android.widget.FrameLayout;
import android.widget.ImageButton;
import android.widget.TextView;
import androidx.activity.BackEventCompat;
import androidx.appcompat.content.res.AppCompatResources;
import androidx.appcompat.graphics.drawable.DrawerArrowDrawable;
import androidx.appcompat.widget.ActionMenuView;
import androidx.appcompat.widget.Toolbar;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.coordinatorlayout.widget.a;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.widget.TextViewCompat;
import com.google.android.material.appbar.MaterialToolbar;
import com.google.android.material.elevation.ElevationOverlayProvider;
import com.google.android.material.internal.ClippableRoundedCornerLayout;
import com.google.android.material.internal.TouchObserverFrameLayout;
import com.google.android.material.search.SearchView;
import defpackage.ag1;
import defpackage.as1;
import defpackage.cs1;
import defpackage.di1;
import defpackage.e03;
import defpackage.fg1;
import defpackage.fw0;
import defpackage.gw0;
import defpackage.hh1;
import defpackage.hs1;
import defpackage.ix0;
import defpackage.jw0;
import defpackage.k7;
import defpackage.m10;
import defpackage.mx0;
import defpackage.nf1;
import defpackage.pg1;
import defpackage.q80;
import defpackage.qf;
import defpackage.rx0;
import defpackage.sr1;
import defpackage.t32;
import defpackage.tr1;
import defpackage.uh1;
import defpackage.ui2;
import defpackage.ur1;
import defpackage.vd2;
import defpackage.wr1;
import defpackage.y12;
import defpackage.yl1;
import defpackage.yr1;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SearchView extends FrameLayout implements a, fw0 {
    public static final int D = uh1.Widget_Material3_SearchView;
    public boolean A;
    public cs1 B;
    public HashMap C;
    public final View a;
    public final ClippableRoundedCornerLayout b;
    public final View c;
    public final View d;
    public final FrameLayout e;
    public final FrameLayout f;
    public final MaterialToolbar g;
    public final Toolbar h;
    public final TextView i;
    public final EditText j;
    public final ImageButton k;
    public final View l;
    public final TouchObserverFrameLayout m;
    public final boolean n;
    public final hs1 o;
    public final jw0 p;
    public final boolean q;
    public final ElevationOverlayProvider r;
    public final LinkedHashSet s;
    public SearchBar t;
    public int u;
    public boolean v;
    public boolean w;
    public boolean x;
    public final int y;
    public boolean z;

    /* JADX WARN: Illegal instructions before constructor call */
    public SearchView(Context context, AttributeSet attributeSet, int i) {
        int i2 = D;
        super(rx0.a(context, attributeSet, i, i2), attributeSet, i);
        this.p = new jw0(this, this);
        this.s = new LinkedHashSet();
        this.u = 16;
        this.B = cs1.HIDDEN;
        Context context2 = getContext();
        TypedArray typedArrayD = y12.d(context2, attributeSet, di1.SearchView, i, i2, new int[0]);
        this.y = typedArrayD.getColor(di1.SearchView_backgroundTint, 0);
        int resourceId = typedArrayD.getResourceId(di1.SearchView_headerLayout, -1);
        int resourceId2 = typedArrayD.getResourceId(di1.SearchView_android_textAppearance, -1);
        String string = typedArrayD.getString(di1.SearchView_android_text);
        String string2 = typedArrayD.getString(di1.SearchView_android_hint);
        String string3 = typedArrayD.getString(di1.SearchView_searchPrefixText);
        boolean z = typedArrayD.getBoolean(di1.SearchView_useDrawerArrowDrawable, false);
        this.v = typedArrayD.getBoolean(di1.SearchView_animateNavigationIcon, true);
        this.w = typedArrayD.getBoolean(di1.SearchView_animateMenuItems, true);
        boolean z2 = typedArrayD.getBoolean(di1.SearchView_hideNavigationIcon, false);
        this.x = typedArrayD.getBoolean(di1.SearchView_autoShowKeyboard, true);
        this.q = typedArrayD.getBoolean(di1.SearchView_backHandlingEnabled, true);
        typedArrayD.recycle();
        LayoutInflater.from(context2).inflate(hh1.mtrl_search_view, this);
        this.n = true;
        this.a = findViewById(pg1.open_search_view_scrim);
        this.b = (ClippableRoundedCornerLayout) findViewById(pg1.open_search_view_root);
        this.c = findViewById(pg1.open_search_view_background);
        this.d = findViewById(pg1.open_search_view_status_bar_spacer);
        this.e = (FrameLayout) findViewById(pg1.open_search_view_header_container);
        this.f = (FrameLayout) findViewById(pg1.open_search_view_toolbar_container);
        this.g = (MaterialToolbar) findViewById(pg1.open_search_view_toolbar);
        this.h = (Toolbar) findViewById(pg1.open_search_view_dummy_toolbar);
        this.i = (TextView) findViewById(pg1.open_search_view_search_prefix);
        this.j = (EditText) findViewById(pg1.open_search_view_edit_text);
        this.k = (ImageButton) findViewById(pg1.open_search_view_clear_button);
        this.l = findViewById(pg1.open_search_view_divider);
        this.m = (TouchObserverFrameLayout) findViewById(pg1.open_search_view_content_container);
        this.o = new hs1(this);
        this.r = new ElevationOverlayProvider(context2);
        setUpRootView();
        setUpBackgroundViewElevationOverlay();
        setUpHeaderLayout(resourceId);
        setSearchPrefixText(string3);
        setUpEditText(resourceId2, string, string2);
        setUpBackButton(z, z2);
        setUpClearButton();
        setUpContentOnTouchListener();
        setUpInsetListeners();
    }

    /* JADX WARN: Code duplicated, block: B:11:0x001a A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:12:0x001b  */
    private Window getActivityWindow() {
        Activity activity;
        for (Context context = getContext(); context instanceof ContextWrapper; context = ((ContextWrapper) context).getBaseContext()) {
            if (context instanceof Activity) {
                activity = (Activity) context;
                if (activity == null) {
                    return null;
                }
                return activity.getWindow();
            }
        }
        activity = null;
        if (activity == null) {
            return null;
        }
        return activity.getWindow();
    }

    private float getOverlayElevation() {
        SearchBar searchBar = this.t;
        return searchBar != null ? searchBar.getCompatElevation() : getResources().getDimension(ag1.m3_searchview_elevation);
    }

    private int getStatusBarHeight() {
        int identifier = getResources().getIdentifier("status_bar_height", "dimen", "android");
        if (identifier > 0) {
            return getResources().getDimensionPixelSize(identifier);
        }
        return 0;
    }

    private void setStatusBarSpacerEnabledInternal(boolean z) {
        this.d.setVisibility(z ? 0 : 8);
    }

    private void setTransitionState(cs1 cs1Var, boolean z) {
        if (this.B.equals(cs1Var)) {
            return;
        }
        if (z) {
            if (cs1Var == cs1.SHOWN) {
                setModalForAccessibility(true);
            } else if (cs1Var == cs1.HIDDEN) {
                setModalForAccessibility(false);
            }
        }
        this.B = cs1Var;
        Iterator it = new LinkedHashSet(this.s).iterator();
        if (!it.hasNext()) {
            h(cs1Var);
        } else {
            it.next().getClass();
            ui2.a();
        }
    }

    private void setUpBackButton(boolean z, boolean z2) {
        MaterialToolbar materialToolbar = this.g;
        if (z2) {
            materialToolbar.setNavigationIcon((Drawable) null);
            return;
        }
        materialToolbar.setNavigationOnClickListener(new sr1(this, (byte) 0));
        if (z) {
            DrawerArrowDrawable drawerArrowDrawable = new DrawerArrowDrawable(getContext());
            drawerArrowDrawable.setColor(ix0.b(nf1.colorOnSurface, this));
            materialToolbar.setNavigationIcon(drawerArrowDrawable);
        }
    }

    private void setUpBackgroundViewElevationOverlay(float f) {
        View view;
        ElevationOverlayProvider elevationOverlayProvider = this.r;
        if (elevationOverlayProvider == null || (view = this.c) == null) {
            return;
        }
        view.setBackgroundColor(elevationOverlayProvider.compositeOverlayIfNeeded(this.y, f));
    }

    private void setUpClearButton() {
        this.k.setOnClickListener(new sr1(this, (byte) 1));
        this.j.addTextChangedListener(new tr1(this, (byte) 1));
    }

    private void setUpContentOnTouchListener() {
        this.m.setOnTouchListener(new m10(this, (byte) 1));
    }

    private void setUpDividerInsetListener() {
        View view = this.l;
        final ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) view.getLayoutParams();
        final int i = marginLayoutParams.leftMargin;
        final int i2 = marginLayoutParams.rightMargin;
        ViewCompat.setOnApplyWindowInsetsListener(view, new OnApplyWindowInsetsListener() { // from class: vr1
            @Override // androidx.core.view.OnApplyWindowInsetsListener
            public final WindowInsetsCompat onApplyWindowInsets(View view2, WindowInsetsCompat windowInsetsCompat) {
                int i3 = SearchView.D;
                int systemWindowInsetLeft = windowInsetsCompat.getSystemWindowInsetLeft() + i;
                ViewGroup.MarginLayoutParams marginLayoutParams2 = marginLayoutParams;
                marginLayoutParams2.leftMargin = systemWindowInsetLeft;
                marginLayoutParams2.rightMargin = windowInsetsCompat.getSystemWindowInsetRight() + i2;
                return windowInsetsCompat;
            }
        });
    }

    private void setUpEditText(int i, String str, String str2) {
        EditText editText = this.j;
        if (i != -1) {
            TextViewCompat.setTextAppearance(editText, i);
        }
        editText.setText(str);
        editText.setHint(str2);
    }

    private void setUpHeaderLayout(int i) {
        if (i != -1) {
            LayoutInflater layoutInflaterFrom = LayoutInflater.from(getContext());
            FrameLayout frameLayout = this.e;
            frameLayout.addView(layoutInflaterFrom.inflate(i, (ViewGroup) frameLayout, false));
            frameLayout.setVisibility(0);
        }
    }

    private void setUpInsetListeners() {
        setUpToolbarInsetListener();
        setUpDividerInsetListener();
        setUpStatusBarSpacerInsetListener();
    }

    private void setUpRootView() {
        this.b.setOnTouchListener(new yr1());
    }

    private void setUpStatusBarSpacer(int i) {
        View view = this.d;
        if (view.getLayoutParams().height != i) {
            view.getLayoutParams().height = i;
            view.requestLayout();
        }
    }

    private void setUpStatusBarSpacerInsetListener() {
        setUpStatusBarSpacer(getStatusBarHeight());
        ViewCompat.setOnApplyWindowInsetsListener(this.d, new wr1(this));
    }

    private void setUpToolbarInsetListener() {
        vd2.b(this.g, new wr1(this));
    }

    public final void a() {
        this.j.post(new ur1(this, (byte) 1));
    }

    @Override // android.view.ViewGroup
    public final void addView(View view, int i, ViewGroup.LayoutParams layoutParams) {
        if (this.n) {
            this.m.addView(view, i, layoutParams);
        } else {
            super.addView(view, i, layoutParams);
        }
    }

    public final boolean b() {
        return this.u == 48;
    }

    public final boolean c() {
        return this.B.equals(cs1.HIDDEN) || this.B.equals(cs1.HIDING);
    }

    @Override // defpackage.fw0
    public final void cancelBackProgress() {
        if (c() || this.t == null || Build.VERSION.SDK_INT < 34) {
            return;
        }
        hs1 hs1Var = this.o;
        hs1Var.m.b(hs1Var.o);
        AnimatorSet animatorSet = hs1Var.n;
        if (animatorSet != null) {
            animatorSet.reverse();
        }
        hs1Var.n = null;
    }

    public final /* synthetic */ void d(WindowInsetsCompat windowInsetsCompat) {
        int systemWindowInsetTop = windowInsetsCompat.getSystemWindowInsetTop();
        setUpStatusBarSpacer(systemWindowInsetTop);
        if (this.A) {
            return;
        }
        setStatusBarSpacerEnabledInternal(systemWindowInsetTop > 0);
    }

    public final void e() {
        if (this.x) {
            this.j.postDelayed(new ur1(this, (byte) 0), 100L);
        }
    }

    public final void f() {
        if (this.B.equals(cs1.SHOWN)) {
            return;
        }
        cs1 cs1Var = this.B;
        cs1 cs1Var2 = cs1.SHOWING;
        if (cs1Var.equals(cs1Var2)) {
            return;
        }
        final hs1 hs1Var = this.o;
        SearchView searchView = hs1Var.a;
        SearchBar searchBar = hs1Var.o;
        ClippableRoundedCornerLayout clippableRoundedCornerLayout = hs1Var.c;
        if (searchBar == null) {
            if (searchView.b()) {
                searchView.postDelayed(new ur1(searchView, (byte) 3), 150L);
            }
            clippableRoundedCornerLayout.setVisibility(4);
            final byte b = 1;
            clippableRoundedCornerLayout.post(new Runnable() { // from class: es1
                @Override // java.lang.Runnable
                public final void run() {
                    byte b2 = b;
                    hs1 hs1Var2 = hs1Var;
                    switch (b2) {
                        case 0:
                            AnimatorSet animatorSetC = hs1Var2.c(true);
                            animatorSetC.addListener(new fs1(hs1Var2, (byte) 0));
                            animatorSetC.start();
                            break;
                        default:
                            ClippableRoundedCornerLayout clippableRoundedCornerLayout2 = hs1Var2.c;
                            clippableRoundedCornerLayout2.setTranslationY(clippableRoundedCornerLayout2.getHeight());
                            AnimatorSet animatorSetG = hs1Var2.g(true);
                            animatorSetG.addListener(new fs1(hs1Var2, (byte) 2));
                            animatorSetG.start();
                            break;
                    }
                }
            });
            return;
        }
        EditText editText = hs1Var.i;
        if (searchView.b()) {
            searchView.e();
        }
        searchView.setTransitionState(cs1Var2);
        Toolbar toolbar = hs1Var.g;
        Menu menu = toolbar.getMenu();
        if (menu != null) {
            menu.clear();
        }
        final byte b2 = 0;
        if (hs1Var.o.getMenuResId() == -1 || !searchView.w) {
            toolbar.setVisibility(8);
        } else {
            toolbar.inflateMenu(hs1Var.o.getMenuResId());
            ActionMenuView actionMenuViewA = t32.a(toolbar);
            if (actionMenuViewA != null) {
                for (int i = 0; i < actionMenuViewA.getChildCount(); i++) {
                    View childAt = actionMenuViewA.getChildAt(i);
                    childAt.setClickable(false);
                    childAt.setFocusable(false);
                    childAt.setFocusableInTouchMode(false);
                }
            }
            toolbar.setVisibility(0);
        }
        editText.setText(hs1Var.o.getText());
        editText.setSelection(editText.getText().length());
        clippableRoundedCornerLayout.setVisibility(4);
        clippableRoundedCornerLayout.post(new Runnable() { // from class: es1
            @Override // java.lang.Runnable
            public final void run() {
                byte b3 = b2;
                hs1 hs1Var2 = hs1Var;
                switch (b3) {
                    case 0:
                        AnimatorSet animatorSetC = hs1Var2.c(true);
                        animatorSetC.addListener(new fs1(hs1Var2, (byte) 0));
                        animatorSetC.start();
                        break;
                    default:
                        ClippableRoundedCornerLayout clippableRoundedCornerLayout2 = hs1Var2.c;
                        clippableRoundedCornerLayout2.setTranslationY(clippableRoundedCornerLayout2.getHeight());
                        AnimatorSet animatorSetG = hs1Var2.g(true);
                        animatorSetG.addListener(new fs1(hs1Var2, (byte) 2));
                        animatorSetG.start();
                        break;
                }
            }
        });
    }

    public final void g(ViewGroup viewGroup, boolean z) {
        for (int i = 0; i < viewGroup.getChildCount(); i++) {
            View childAt = viewGroup.getChildAt(i);
            if (childAt != this) {
                if (childAt.findViewById(this.b.getId()) != null) {
                    g((ViewGroup) childAt, z);
                } else {
                    HashMap map = this.C;
                    if (z) {
                        map.put(childAt, Integer.valueOf(childAt.getImportantForAccessibility()));
                        ViewCompat.setImportantForAccessibility(childAt, 4);
                    } else if (map != null && map.containsKey(childAt)) {
                        ViewCompat.setImportantForAccessibility(childAt, ((Integer) this.C.get(childAt)).intValue());
                    }
                }
            }
        }
    }

    public mx0 getBackHelper() {
        return this.o.m;
    }

    @Override // androidx.coordinatorlayout.widget.a
    public CoordinatorLayout.Behavior<SearchView> getBehavior() {
        return new Behavior();
    }

    public cs1 getCurrentTransitionState() {
        return this.B;
    }

    public int getDefaultNavigationIconResource() {
        return fg1.ic_arrow_back_black_24;
    }

    public EditText getEditText() {
        return this.j;
    }

    public CharSequence getHint() {
        return this.j.getHint();
    }

    public TextView getSearchPrefix() {
        return this.i;
    }

    public CharSequence getSearchPrefixText() {
        return this.i.getText();
    }

    public int getSoftInputMode() {
        return this.u;
    }

    public Editable getText() {
        return this.j.getText();
    }

    public Toolbar getToolbar() {
        return this.g;
    }

    public final void h(cs1 cs1Var) {
        gw0 gw0Var;
        if (this.t == null || !this.q) {
            return;
        }
        boolean zEquals = cs1Var.equals(cs1.SHOWN);
        jw0 jw0Var = this.p;
        if (zEquals) {
            jw0Var.a(false);
        } else {
            if (!cs1Var.equals(cs1.HIDDEN) || (gw0Var = jw0Var.a) == null) {
                return;
            }
            gw0Var.c(jw0Var.c);
        }
    }

    @Override // defpackage.fw0
    public final void handleBackInvoked() {
        if (c()) {
            return;
        }
        hs1 hs1Var = this.o;
        mx0 mx0Var = hs1Var.m;
        BackEventCompat backEventCompat = mx0Var.b;
        mx0Var.b = null;
        if (Build.VERSION.SDK_INT < 34 || this.t == null || backEventCompat == null) {
            if (this.B.equals(cs1.HIDDEN) || this.B.equals(cs1.HIDING)) {
                return;
            }
            hs1Var.i();
            return;
        }
        long totalDuration = hs1Var.i().getTotalDuration();
        mx0 mx0Var2 = hs1Var.m;
        AnimatorSet animatorSetC = mx0Var2.c(hs1Var.o);
        animatorSetC.setDuration(totalDuration);
        animatorSetC.start();
        mx0Var2.e = qf.HUE_RED;
        mx0Var2.f = null;
        mx0Var2.g = null;
        if (hs1Var.n != null) {
            hs1Var.b(false).start();
            hs1Var.n.resume();
        }
        hs1Var.n = null;
    }

    public final void i() {
        ImageButton imageButtonB = t32.b(this.g);
        if (imageButtonB == null) {
            return;
        }
        int i = this.b.getVisibility() == 0 ? 1 : 0;
        Drawable drawableUnwrap = DrawableCompat.unwrap(imageButtonB.getDrawable());
        if (drawableUnwrap instanceof DrawerArrowDrawable) {
            ((DrawerArrowDrawable) drawableUnwrap).setProgress(i);
        }
        if (drawableUnwrap instanceof q80) {
            ((q80) drawableUnwrap).a(i);
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        e03.y(this);
    }

    @Override // android.view.View
    public final void onFinishInflate() {
        super.onFinishInflate();
        Window activityWindow = getActivityWindow();
        if (activityWindow != null) {
            this.u = activityWindow.getAttributes().softInputMode;
        }
    }

    @Override // android.view.View
    public final void onRestoreInstanceState(Parcelable parcelable) {
        if (!(parcelable instanceof as1)) {
            super.onRestoreInstanceState(parcelable);
            return;
        }
        as1 as1Var = (as1) parcelable;
        super.onRestoreInstanceState(as1Var.a);
        setText(as1Var.b);
        setVisible(as1Var.c == 0);
    }

    @Override // android.view.View
    public final Parcelable onSaveInstanceState() {
        as1 as1Var = new as1(super.onSaveInstanceState());
        Editable text = getText();
        as1Var.b = text == null ? null : text.toString();
        as1Var.c = this.b.getVisibility();
        return as1Var;
    }

    public void setAnimatedNavigationIcon(boolean z) {
        this.v = z;
    }

    public void setAutoShowKeyboard(boolean z) {
        this.x = z;
    }

    @Override // android.view.View
    public void setElevation(float f) {
        super.setElevation(f);
        setUpBackgroundViewElevationOverlay(f);
    }

    public void setHint(CharSequence charSequence) {
        this.j.setHint(charSequence);
    }

    public void setMenuItemsAnimated(boolean z) {
        this.w = z;
    }

    public void setModalForAccessibility(boolean z) {
        ViewGroup viewGroup = (ViewGroup) getRootView();
        if (z) {
            this.C = new HashMap(viewGroup.getChildCount());
        }
        g(viewGroup, z);
        if (z) {
            return;
        }
        this.C = null;
    }

    public void setOnMenuItemClickListener(Toolbar.OnMenuItemClickListener onMenuItemClickListener) {
        this.g.setOnMenuItemClickListener(onMenuItemClickListener);
    }

    public void setSearchPrefixText(CharSequence charSequence) {
        TextView textView = this.i;
        textView.setText(charSequence);
        textView.setVisibility(TextUtils.isEmpty(charSequence) ? 8 : 0);
    }

    public void setStatusBarSpacerEnabled(boolean z) {
        this.A = true;
        setStatusBarSpacerEnabledInternal(z);
    }

    public void setText(CharSequence charSequence) {
        this.j.setText(charSequence);
    }

    public void setToolbarTouchscreenBlocksFocus(boolean z) {
        this.g.setTouchscreenBlocksFocus(z);
    }

    public void setUseWindowInsetsController(boolean z) {
        this.z = z;
    }

    public void setVisible(boolean z) {
        ClippableRoundedCornerLayout clippableRoundedCornerLayout = this.b;
        boolean z2 = clippableRoundedCornerLayout.getVisibility() == 0;
        clippableRoundedCornerLayout.setVisibility(z ? 0 : 8);
        i();
        setTransitionState(z ? cs1.SHOWN : cs1.HIDDEN, z2 != z);
    }

    public void setupWithSearchBar(SearchBar searchBar) {
        this.t = searchBar;
        this.o.o = searchBar;
        if (searchBar != null) {
            byte b = 2;
            searchBar.setOnClickListener(new sr1(this, b));
            if (Build.VERSION.SDK_INT >= 34) {
                try {
                    searchBar.setHandwritingDelegatorCallback(new ur1(this, b));
                    this.j.setIsHandwritingDelegate(true);
                } catch (LinkageError unused) {
                }
            }
        }
        MaterialToolbar materialToolbar = this.g;
        if (materialToolbar != null && !(DrawableCompat.unwrap(materialToolbar.getNavigationIcon()) instanceof DrawerArrowDrawable)) {
            int defaultNavigationIconResource = getDefaultNavigationIconResource();
            if (this.t == null) {
                materialToolbar.setNavigationIcon(defaultNavigationIconResource);
            } else {
                Drawable drawableWrap = DrawableCompat.wrap(AppCompatResources.getDrawable(getContext(), defaultNavigationIconResource).mutate());
                if (materialToolbar.getNavigationIconTint() != null) {
                    DrawableCompat.setTint(drawableWrap, materialToolbar.getNavigationIconTint().intValue());
                }
                materialToolbar.setNavigationIcon(new q80(this.t.getNavigationIcon(), drawableWrap));
                i();
            }
        }
        setUpBackgroundViewElevationOverlay();
        h(getCurrentTransitionState());
    }

    @Override // defpackage.fw0
    public final void startBackProgress(BackEventCompat backEventCompat) {
        if (c() || this.t == null) {
            return;
        }
        hs1 hs1Var = this.o;
        hs1Var.m.e(backEventCompat, hs1Var.o);
    }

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
    @Override // defpackage.fw0
    public final void updateBackProgress(BackEventCompat backEventCompat) {
        if (c() || this.t == null || Build.VERSION.SDK_INT < 34) {
            return;
        }
        hs1 hs1Var = this.o;
        SearchView searchView = hs1Var.a;
        if (backEventCompat.getProgress() <= qf.HUE_RED) {
            return;
        }
        mx0 mx0Var = hs1Var.m;
        SearchBar searchBar = hs1Var.o;
        mx0Var.f(backEventCompat, searchBar, searchBar.getCornerSize());
        AnimatorSet animatorSet = hs1Var.n;
        if (animatorSet != null) {
            animatorSet.setCurrentPlayTime((long) (backEventCompat.getProgress() * hs1Var.n.getDuration()));
            return;
        }
        if (searchView.b()) {
            searchView.a();
        }
        if (searchView.v) {
            AnimatorSet animatorSet2 = new AnimatorSet();
            hs1Var.a(animatorSet2);
            animatorSet2.setDuration(250L);
            animatorSet2.setInterpolator(yl1.a(false, k7.FAST_OUT_SLOW_IN_INTERPOLATOR));
            hs1Var.n = animatorSet2;
            animatorSet2.start();
            hs1Var.n.pause();
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Behavior extends CoordinatorLayout.Behavior<SearchView> {
        public Behavior() {
        }

        @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
        public final boolean onDependentViewChanged(CoordinatorLayout coordinatorLayout, View view, View view2) {
            SearchView searchView = (SearchView) view;
            if (searchView.t != null || !(view2 instanceof SearchBar)) {
                return false;
            }
            searchView.setupWithSearchBar((SearchBar) view2);
            return false;
        }

        public Behavior(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
        }
    }

    public void setHint(int i) {
        this.j.setHint(i);
    }

    public void setText(int i) {
        this.j.setText(i);
    }

    private void setUpBackgroundViewElevationOverlay() {
        setUpBackgroundViewElevationOverlay(getOverlayElevation());
    }

    public void setTransitionState(cs1 cs1Var) {
        setTransitionState(cs1Var, true);
    }

    public SearchView(Context context, AttributeSet attributeSet) {
        this(context, attributeSet, nf1.materialSearchViewStyle);
    }
}
