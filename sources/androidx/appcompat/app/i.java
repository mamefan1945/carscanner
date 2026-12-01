package androidx.appcompat.app;

import android.R;
import android.app.Activity;
import android.app.Dialog;
import android.content.Context;
import android.content.res.Configuration;
import android.content.res.TypedArray;
import android.graphics.drawable.Drawable;
import android.util.TypedValue;
import android.view.ContextThemeWrapper;
import android.view.KeyCharacterMap;
import android.view.KeyEvent;
import android.view.LayoutInflater;
import android.view.View;
import android.view.animation.AccelerateInterpolator;
import android.view.animation.DecelerateInterpolator;
import android.widget.SpinnerAdapter;
import androidx.appcompat.view.ActionMode;
import androidx.appcompat.view.menu.MenuBuilder;
import androidx.appcompat.widget.ActionBarContainer;
import androidx.appcompat.widget.ActionBarContextView;
import androidx.appcompat.widget.ActionBarOverlayLayout;
import androidx.appcompat.widget.DecorToolbar;
import androidx.appcompat.widget.ScrollingTabContainerView;
import androidx.appcompat.widget.Toolbar;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewPropertyAnimatorCompat;
import androidx.fragment.app.FragmentActivity;
import androidx.fragment.app.FragmentTransaction;
import defpackage.bf2;
import defpackage.cf2;
import defpackage.fd2;
import defpackage.k11;
import defpackage.l1;
import defpackage.my1;
import defpackage.ni1;
import defpackage.o1;
import defpackage.of1;
import defpackage.qf;
import defpackage.qf1;
import defpackage.rg1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends ActionBar implements l1 {
    public static final AccelerateInterpolator F = new AccelerateInterpolator();
    public static final DecelerateInterpolator G = new DecelerateInterpolator();
    public boolean A;
    public boolean B;
    public Context a;
    public Context b;
    public final Activity c;
    public ActionBarOverlayLayout d;
    public ActionBarContainer e;
    public DecorToolbar f;
    public ActionBarContextView g;
    public final View h;
    public ScrollingTabContainerView i;
    public h k;
    public boolean m;
    public cf2 n;
    public cf2 o;
    public ActionMode.Callback p;
    public boolean q;
    public boolean s;
    public boolean v;
    public boolean w;
    public boolean x;
    public fd2 z;
    public final ArrayList j = new ArrayList();
    public int l = -1;
    public final ArrayList r = new ArrayList();
    public int t = 0;
    public boolean u = true;
    public boolean y = true;
    public final bf2 C = new bf2(this, 0);
    public final bf2 D = new bf2(this, 1);
    public final k11 E = new k11(this, 13);

    public i(Activity activity, boolean z) {
        this.c = activity;
        View decorView = activity.getWindow().getDecorView();
        e(decorView);
        if (z) {
            return;
        }
        this.h = decorView.findViewById(R.id.content);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void addOnMenuVisibilityListener(ActionBar.OnMenuVisibilityListener onMenuVisibilityListener) {
        this.r.add(onMenuVisibilityListener);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void addTab(ActionBar.Tab tab, boolean z) {
        d();
        this.i.addTab(tab, z);
        c(tab, this.j.size());
        if (z) {
            selectTab(tab);
        }
    }

    public final void b(boolean z) {
        ViewPropertyAnimatorCompat viewPropertyAnimatorCompat;
        ViewPropertyAnimatorCompat viewPropertyAnimatorCompat2;
        boolean z2 = this.x;
        if (z) {
            if (!z2) {
                this.x = true;
                ActionBarOverlayLayout actionBarOverlayLayout = this.d;
                if (actionBarOverlayLayout != null) {
                    actionBarOverlayLayout.setShowingForActionMode(true);
                }
                g(false);
            }
        } else if (z2) {
            this.x = false;
            ActionBarOverlayLayout actionBarOverlayLayout2 = this.d;
            if (actionBarOverlayLayout2 != null) {
                actionBarOverlayLayout2.setShowingForActionMode(false);
            }
            g(false);
        }
        boolean zIsLaidOut = this.e.isLaidOut();
        DecorToolbar decorToolbar = this.f;
        if (!zIsLaidOut) {
            if (z) {
                decorToolbar.setVisibility(4);
                this.g.setVisibility(0);
                return;
            } else {
                decorToolbar.setVisibility(0);
                this.g.setVisibility(8);
                return;
            }
        }
        if (z) {
            viewPropertyAnimatorCompat = decorToolbar.setupAnimatorToVisibility(4, 100L);
            viewPropertyAnimatorCompat2 = this.g.setupAnimatorToVisibility(0, 200L);
        } else {
            ViewPropertyAnimatorCompat viewPropertyAnimatorCompat3 = decorToolbar.setupAnimatorToVisibility(0, 200L);
            viewPropertyAnimatorCompat = this.g.setupAnimatorToVisibility(8, 100L);
            viewPropertyAnimatorCompat2 = viewPropertyAnimatorCompat3;
        }
        fd2 fd2Var = new fd2();
        ArrayList arrayList = fd2Var.a;
        arrayList.add(viewPropertyAnimatorCompat);
        viewPropertyAnimatorCompat2.setStartDelay(viewPropertyAnimatorCompat.getDuration());
        arrayList.add(viewPropertyAnimatorCompat2);
        fd2Var.b();
    }

    public final void c(ActionBar.Tab tab, int i) {
        h hVar = (h) tab;
        if (hVar.a == null) {
            my1.k("Action Bar Tab must have a Callback");
            return;
        }
        hVar.f = i;
        ArrayList arrayList = this.j;
        arrayList.add(i, hVar);
        int size = arrayList.size();
        while (true) {
            i++;
            if (i >= size) {
                return;
            } else {
                ((h) arrayList.get(i)).f = i;
            }
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final boolean collapseActionView() {
        DecorToolbar decorToolbar = this.f;
        if (decorToolbar == null || !decorToolbar.hasExpandedActionView()) {
            return false;
        }
        this.f.collapseActionView();
        return true;
    }

    public final void d() {
        if (this.i != null) {
            return;
        }
        ScrollingTabContainerView scrollingTabContainerView = new ScrollingTabContainerView(this.a);
        if (this.s) {
            scrollingTabContainerView.setVisibility(0);
            this.f.setEmbeddedTabView(scrollingTabContainerView);
        } else {
            if (this.f.getNavigationMode() == 2) {
                scrollingTabContainerView.setVisibility(0);
                ActionBarOverlayLayout actionBarOverlayLayout = this.d;
                if (actionBarOverlayLayout != null) {
                    ViewCompat.requestApplyInsets(actionBarOverlayLayout);
                }
            } else {
                scrollingTabContainerView.setVisibility(8);
            }
            this.e.setTabContainer(scrollingTabContainerView);
        }
        this.i = scrollingTabContainerView;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void dispatchMenuVisibilityChanged(boolean z) {
        if (z == this.q) {
            return;
        }
        this.q = z;
        ArrayList arrayList = this.r;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            ((ActionBar.OnMenuVisibilityListener) arrayList.get(i)).onMenuVisibilityChanged(z);
        }
    }

    public final void e(View view) {
        DecorToolbar wrapper;
        ActionBarOverlayLayout actionBarOverlayLayout = (ActionBarOverlayLayout) view.findViewById(rg1.decor_content_parent);
        this.d = actionBarOverlayLayout;
        if (actionBarOverlayLayout != null) {
            actionBarOverlayLayout.setActionBarVisibilityCallback(this);
        }
        KeyEvent.Callback callbackFindViewById = view.findViewById(rg1.action_bar);
        if (callbackFindViewById instanceof DecorToolbar) {
            wrapper = (DecorToolbar) callbackFindViewById;
        } else {
            if (!(callbackFindViewById instanceof Toolbar)) {
                throw new IllegalStateException("Can't make a decor toolbar out of ".concat(callbackFindViewById != null ? callbackFindViewById.getClass().getSimpleName() : "null"));
            }
            wrapper = ((Toolbar) callbackFindViewById).getWrapper();
        }
        this.f = wrapper;
        this.g = (ActionBarContextView) view.findViewById(rg1.action_context_bar);
        ActionBarContainer actionBarContainer = (ActionBarContainer) view.findViewById(rg1.action_bar_container);
        this.e = actionBarContainer;
        DecorToolbar decorToolbar = this.f;
        if (decorToolbar == null || this.g == null || actionBarContainer == null) {
            my1.k(i.class.getSimpleName().concat(" can only be used with a compatible window decor layout"));
            return;
        }
        this.a = decorToolbar.getContext();
        boolean z = (this.f.getDisplayOptions() & 4) != 0;
        if (z) {
            this.m = true;
        }
        Context context = o1.a(this.a).a;
        setHomeButtonEnabled(context.getApplicationInfo().targetSdkVersion < 14 || z);
        f(context.getResources().getBoolean(qf1.abc_action_bar_embed_tabs));
        TypedArray typedArrayObtainStyledAttributes = this.a.obtainStyledAttributes(null, ni1.ActionBar, of1.actionBarStyle, 0);
        if (typedArrayObtainStyledAttributes.getBoolean(ni1.ActionBar_hideOnContentScroll, false)) {
            setHideOnContentScrollEnabled(true);
        }
        int dimensionPixelSize = typedArrayObtainStyledAttributes.getDimensionPixelSize(ni1.ActionBar_elevation, 0);
        if (dimensionPixelSize != 0) {
            setElevation(dimensionPixelSize);
        }
        typedArrayObtainStyledAttributes.recycle();
    }

    public final void f(boolean z) {
        this.s = z;
        if (z) {
            this.e.setTabContainer(null);
            this.f.setEmbeddedTabView(this.i);
        } else {
            this.f.setEmbeddedTabView(null);
            this.e.setTabContainer(this.i);
        }
        boolean z2 = this.f.getNavigationMode() == 2;
        ScrollingTabContainerView scrollingTabContainerView = this.i;
        if (scrollingTabContainerView != null) {
            if (z2) {
                scrollingTabContainerView.setVisibility(0);
                ActionBarOverlayLayout actionBarOverlayLayout = this.d;
                if (actionBarOverlayLayout != null) {
                    ViewCompat.requestApplyInsets(actionBarOverlayLayout);
                }
            } else {
                scrollingTabContainerView.setVisibility(8);
            }
        }
        this.f.setCollapsible(!this.s && z2);
        this.d.setHasNonEmbeddedTabs(!this.s && z2);
    }

    public final void g(boolean z) {
        boolean z2 = this.x || !(this.v || this.w);
        boolean z3 = this.y;
        k11 k11Var = this.E;
        View view = this.h;
        if (!z2) {
            if (z3) {
                this.y = false;
                fd2 fd2Var = this.z;
                if (fd2Var != null) {
                    fd2Var.a();
                }
                int i = this.t;
                bf2 bf2Var = this.C;
                if (i != 0 || (!this.A && !z)) {
                    bf2Var.onAnimationEnd(null);
                    return;
                }
                this.e.setAlpha(1.0f);
                this.e.setTransitioning(true);
                fd2 fd2Var2 = new fd2();
                float f = -this.e.getHeight();
                if (z) {
                    int[] iArr = {0, 0};
                    this.e.getLocationInWindow(iArr);
                    f -= iArr[1];
                }
                ViewPropertyAnimatorCompat viewPropertyAnimatorCompatTranslationY = ViewCompat.animate(this.e).translationY(f);
                viewPropertyAnimatorCompatTranslationY.setUpdateListener(k11Var);
                boolean z4 = fd2Var2.e;
                ArrayList arrayList = fd2Var2.a;
                if (!z4) {
                    arrayList.add(viewPropertyAnimatorCompatTranslationY);
                }
                if (this.u && view != null) {
                    ViewPropertyAnimatorCompat viewPropertyAnimatorCompatTranslationY2 = ViewCompat.animate(view).translationY(f);
                    if (!fd2Var2.e) {
                        arrayList.add(viewPropertyAnimatorCompatTranslationY2);
                    }
                }
                boolean z5 = fd2Var2.e;
                if (!z5) {
                    fd2Var2.c = F;
                }
                if (!z5) {
                    fd2Var2.b = 250L;
                }
                if (!z5) {
                    fd2Var2.d = bf2Var;
                }
                this.z = fd2Var2;
                fd2Var2.b();
                return;
            }
            return;
        }
        if (z3) {
            return;
        }
        this.y = true;
        fd2 fd2Var3 = this.z;
        if (fd2Var3 != null) {
            fd2Var3.a();
        }
        this.e.setVisibility(0);
        int i2 = this.t;
        bf2 bf2Var2 = this.D;
        if (i2 == 0 && (this.A || z)) {
            this.e.setTranslationY(qf.HUE_RED);
            float f2 = -this.e.getHeight();
            if (z) {
                int[] iArr2 = {0, 0};
                this.e.getLocationInWindow(iArr2);
                f2 -= iArr2[1];
            }
            this.e.setTranslationY(f2);
            fd2 fd2Var4 = new fd2();
            ViewPropertyAnimatorCompat viewPropertyAnimatorCompatTranslationY3 = ViewCompat.animate(this.e).translationY(qf.HUE_RED);
            viewPropertyAnimatorCompatTranslationY3.setUpdateListener(k11Var);
            boolean z6 = fd2Var4.e;
            ArrayList arrayList2 = fd2Var4.a;
            if (!z6) {
                arrayList2.add(viewPropertyAnimatorCompatTranslationY3);
            }
            if (this.u && view != null) {
                view.setTranslationY(f2);
                ViewPropertyAnimatorCompat viewPropertyAnimatorCompatTranslationY4 = ViewCompat.animate(view).translationY(qf.HUE_RED);
                if (!fd2Var4.e) {
                    arrayList2.add(viewPropertyAnimatorCompatTranslationY4);
                }
            }
            boolean z7 = fd2Var4.e;
            if (!z7) {
                fd2Var4.c = G;
            }
            if (!z7) {
                fd2Var4.b = 250L;
            }
            if (!z7) {
                fd2Var4.d = bf2Var2;
            }
            this.z = fd2Var4;
            fd2Var4.b();
        } else {
            this.e.setAlpha(1.0f);
            this.e.setTranslationY(qf.HUE_RED);
            if (this.u && view != null) {
                view.setTranslationY(qf.HUE_RED);
            }
            bf2Var2.onAnimationEnd(null);
        }
        ActionBarOverlayLayout actionBarOverlayLayout = this.d;
        if (actionBarOverlayLayout != null) {
            ViewCompat.requestApplyInsets(actionBarOverlayLayout);
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final View getCustomView() {
        return this.f.getCustomView();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getDisplayOptions() {
        return this.f.getDisplayOptions();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final float getElevation() {
        return ViewCompat.getElevation(this.e);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getHeight() {
        return this.e.getHeight();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getHideOffset() {
        return this.d.getActionBarHideOffset();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getNavigationItemCount() {
        int navigationMode = this.f.getNavigationMode();
        if (navigationMode == 1) {
            return this.f.getDropdownItemCount();
        }
        if (navigationMode != 2) {
            return 0;
        }
        return this.j.size();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getNavigationMode() {
        return this.f.getNavigationMode();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getSelectedNavigationIndex() {
        h hVar;
        int navigationMode = this.f.getNavigationMode();
        if (navigationMode == 1) {
            return this.f.getDropdownSelectedPosition();
        }
        if (navigationMode == 2 && (hVar = this.k) != null) {
            return hVar.f;
        }
        return -1;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final ActionBar.Tab getSelectedTab() {
        return this.k;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final CharSequence getSubtitle() {
        return this.f.getSubtitle();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final ActionBar.Tab getTabAt(int i) {
        return (ActionBar.Tab) this.j.get(i);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final int getTabCount() {
        return this.j.size();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final Context getThemedContext() {
        Context context = this.b;
        if (context != null) {
            return context;
        }
        TypedValue typedValue = new TypedValue();
        this.a.getTheme().resolveAttribute(of1.actionBarWidgetTheme, typedValue, true);
        int i = typedValue.resourceId;
        if (i != 0) {
            ContextThemeWrapper contextThemeWrapper = new ContextThemeWrapper(this.a, i);
            this.b = contextThemeWrapper;
            return contextThemeWrapper;
        }
        Context context2 = this.a;
        this.b = context2;
        return context2;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final CharSequence getTitle() {
        return this.f.getTitle();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void hide() {
        if (this.v) {
            return;
        }
        this.v = true;
        g(false);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final boolean isHideOnContentScrollEnabled() {
        return this.d.i;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final boolean isShowing() {
        int height = this.e.getHeight();
        if (this.y) {
            return height == 0 || this.d.getActionBarHideOffset() < height;
        }
        return false;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final boolean isTitleTruncated() {
        DecorToolbar decorToolbar = this.f;
        return decorToolbar != null && decorToolbar.isTitleTruncated();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final ActionBar.Tab newTab() {
        return new h(this);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void onConfigurationChanged(Configuration configuration) {
        f(o1.a(this.a).a.getResources().getBoolean(qf1.abc_action_bar_embed_tabs));
    }

    @Override // androidx.appcompat.app.ActionBar
    public final boolean onKeyShortcut(int i, KeyEvent keyEvent) {
        MenuBuilder menuBuilder;
        cf2 cf2Var = this.n;
        if (cf2Var == null || (menuBuilder = cf2Var.d) == null) {
            return false;
        }
        menuBuilder.setQwertyMode(KeyCharacterMap.load(keyEvent != null ? keyEvent.getDeviceId() : -1).getKeyboardType() != 1);
        return menuBuilder.performShortcut(i, keyEvent, 0);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void removeAllTabs() {
        if (this.k != null) {
            selectTab(null);
        }
        this.j.clear();
        ScrollingTabContainerView scrollingTabContainerView = this.i;
        if (scrollingTabContainerView != null) {
            scrollingTabContainerView.removeAllTabs();
        }
        this.l = -1;
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void removeOnMenuVisibilityListener(ActionBar.OnMenuVisibilityListener onMenuVisibilityListener) {
        this.r.remove(onMenuVisibilityListener);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void removeTab(ActionBar.Tab tab) {
        removeTabAt(tab.getPosition());
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void removeTabAt(int i) {
        ScrollingTabContainerView scrollingTabContainerView = this.i;
        if (scrollingTabContainerView == null) {
            return;
        }
        h hVar = this.k;
        int i2 = hVar != null ? hVar.f : this.l;
        scrollingTabContainerView.removeTabAt(i);
        ArrayList arrayList = this.j;
        h hVar2 = (h) arrayList.remove(i);
        if (hVar2 != null) {
            hVar2.f = -1;
        }
        int size = arrayList.size();
        for (int i3 = i; i3 < size; i3++) {
            ((h) arrayList.get(i3)).f = i3;
        }
        if (i2 == i) {
            selectTab(arrayList.isEmpty() ? null : (ActionBar.Tab) arrayList.get(Math.max(0, i - 1)));
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void selectTab(ActionBar.Tab tab) {
        if (this.f.getNavigationMode() != 2) {
            this.l = tab != null ? tab.getPosition() : -1;
            return;
        }
        Activity activity = this.c;
        FragmentTransaction fragmentTransactionDisallowAddToBackStack = (!(activity instanceof FragmentActivity) || this.f.getViewGroup().isInEditMode()) ? null : ((FragmentActivity) activity).getSupportFragmentManager().beginTransaction().disallowAddToBackStack();
        h hVar = this.k;
        if (hVar != tab) {
            this.i.setTabSelected(tab != null ? tab.getPosition() : -1);
            h hVar2 = this.k;
            if (hVar2 != null) {
                hVar2.a.onTabUnselected(hVar2, fragmentTransactionDisallowAddToBackStack);
            }
            h hVar3 = (h) tab;
            this.k = hVar3;
            if (hVar3 != null) {
                hVar3.a.onTabSelected(hVar3, fragmentTransactionDisallowAddToBackStack);
            }
        } else if (hVar != null) {
            hVar.a.onTabReselected(hVar, fragmentTransactionDisallowAddToBackStack);
            this.i.animateToTab(tab.getPosition());
        }
        if (fragmentTransactionDisallowAddToBackStack == null || fragmentTransactionDisallowAddToBackStack.isEmpty()) {
            return;
        }
        fragmentTransactionDisallowAddToBackStack.commit();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setBackgroundDrawable(Drawable drawable) {
        this.e.setPrimaryBackground(drawable);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setCustomView(int i) {
        setCustomView(LayoutInflater.from(getThemedContext()).inflate(i, this.f.getViewGroup(), false));
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDefaultDisplayHomeAsUpEnabled(boolean z) {
        if (this.m) {
            return;
        }
        setDisplayHomeAsUpEnabled(z);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayHomeAsUpEnabled(boolean z) {
        setDisplayOptions(z ? 4 : 0, 4);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayOptions(int i, int i2) {
        int displayOptions = this.f.getDisplayOptions();
        if ((i2 & 4) != 0) {
            this.m = true;
        }
        this.f.setDisplayOptions((i & i2) | ((~i2) & displayOptions));
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayShowCustomEnabled(boolean z) {
        setDisplayOptions(z ? 16 : 0, 16);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayShowHomeEnabled(boolean z) {
        setDisplayOptions(z ? 2 : 0, 2);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayShowTitleEnabled(boolean z) {
        setDisplayOptions(z ? 8 : 0, 8);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayUseLogoEnabled(boolean z) {
        setDisplayOptions(z ? 1 : 0, 1);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setElevation(float f) {
        ViewCompat.setElevation(this.e, f);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHideOffset(int i) {
        if (i == 0 || this.d.g) {
            this.d.setActionBarHideOffset(i);
        } else {
            my1.k("Action bar must be in overlay mode (Window.FEATURE_OVERLAY_ACTION_BAR) to set a non-zero hide offset");
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHideOnContentScrollEnabled(boolean z) {
        if (z && !this.d.g) {
            my1.k("Action bar must be in overlay mode (Window.FEATURE_OVERLAY_ACTION_BAR) to enable hide on content scroll");
        } else {
            this.B = z;
            this.d.setHideOnContentScrollEnabled(z);
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHomeActionContentDescription(CharSequence charSequence) {
        this.f.setNavigationContentDescription(charSequence);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHomeAsUpIndicator(Drawable drawable) {
        this.f.setNavigationIcon(drawable);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHomeButtonEnabled(boolean z) {
        this.f.setHomeButtonEnabled(z);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setIcon(int i) {
        this.f.setIcon(i);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setListNavigationCallbacks(SpinnerAdapter spinnerAdapter, ActionBar.OnNavigationListener onNavigationListener) {
        this.f.setDropdownParams(spinnerAdapter, new f(onNavigationListener));
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setLogo(int i) {
        this.f.setLogo(i);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setNavigationMode(int i) {
        ActionBarOverlayLayout actionBarOverlayLayout;
        int navigationMode = this.f.getNavigationMode();
        if (navigationMode == 2) {
            this.l = getSelectedNavigationIndex();
            selectTab(null);
            this.i.setVisibility(8);
        }
        if (navigationMode != i && !this.s && (actionBarOverlayLayout = this.d) != null) {
            ViewCompat.requestApplyInsets(actionBarOverlayLayout);
        }
        this.f.setNavigationMode(i);
        boolean z = false;
        if (i == 2) {
            d();
            this.i.setVisibility(0);
            int i2 = this.l;
            if (i2 != -1) {
                setSelectedNavigationItem(i2);
                this.l = -1;
            }
        }
        this.f.setCollapsible(i == 2 && !this.s);
        ActionBarOverlayLayout actionBarOverlayLayout2 = this.d;
        if (i == 2 && !this.s) {
            z = true;
        }
        actionBarOverlayLayout2.setHasNonEmbeddedTabs(z);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setSelectedNavigationItem(int i) {
        int navigationMode = this.f.getNavigationMode();
        if (navigationMode == 1) {
            this.f.setDropdownSelectedPosition(i);
        } else if (navigationMode == 2) {
            selectTab((ActionBar.Tab) this.j.get(i));
        } else {
            my1.k("setSelectedNavigationIndex not valid for current navigation mode");
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setShowHideAnimationEnabled(boolean z) {
        fd2 fd2Var;
        this.A = z;
        if (z || (fd2Var = this.z) == null) {
            return;
        }
        fd2Var.a();
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setStackedBackgroundDrawable(Drawable drawable) {
        this.e.setStackedBackground(drawable);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setSubtitle(int i) {
        setSubtitle(this.a.getString(i));
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setTitle(int i) {
        setTitle(this.a.getString(i));
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setWindowTitle(CharSequence charSequence) {
        this.f.setWindowTitle(charSequence);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void show() {
        if (this.v) {
            this.v = false;
            g(false);
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final ActionMode startActionMode(ActionMode.Callback callback) {
        cf2 cf2Var = this.n;
        if (cf2Var != null) {
            cf2Var.finish();
        }
        this.d.setHideOnContentScrollEnabled(false);
        this.g.g();
        cf2 cf2Var2 = new cf2(this, this.g.getContext(), callback);
        MenuBuilder menuBuilder = cf2Var2.d;
        menuBuilder.stopDispatchingItemsChanged();
        try {
            boolean zOnCreateActionMode = cf2Var2.e.onCreateActionMode(cf2Var2, menuBuilder);
            menuBuilder.startDispatchingItemsChanged();
            if (!zOnCreateActionMode) {
                return null;
            }
            this.n = cf2Var2;
            cf2Var2.invalidate();
            this.g.e(cf2Var2);
            b(true);
            return cf2Var2;
        } catch (Throwable th) {
            menuBuilder.startDispatchingItemsChanged();
            throw th;
        }
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHomeActionContentDescription(int i) {
        this.f.setNavigationContentDescription(i);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setHomeAsUpIndicator(int i) {
        this.f.setNavigationIcon(i);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setIcon(Drawable drawable) {
        this.f.setIcon(drawable);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setLogo(Drawable drawable) {
        this.f.setLogo(drawable);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setSubtitle(CharSequence charSequence) {
        this.f.setSubtitle(charSequence);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setTitle(CharSequence charSequence) {
        this.f.setTitle(charSequence);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setSplitBackgroundDrawable(Drawable drawable) {
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void addTab(ActionBar.Tab tab, int i) {
        addTab(tab, i, this.j.isEmpty());
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setCustomView(View view) {
        this.f.setCustomView(view);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setDisplayOptions(int i) {
        if ((i & 4) != 0) {
            this.m = true;
        }
        this.f.setDisplayOptions(i);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void addTab(ActionBar.Tab tab) {
        addTab(tab, this.j.isEmpty());
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void setCustomView(View view, ActionBar.LayoutParams layoutParams) {
        view.setLayoutParams(layoutParams);
        this.f.setCustomView(view);
    }

    @Override // androidx.appcompat.app.ActionBar
    public final void addTab(ActionBar.Tab tab, int i, boolean z) {
        d();
        this.i.addTab(tab, i, z);
        c(tab, i);
        if (z) {
            selectTab(tab);
        }
    }

    public i(Dialog dialog) {
        e(dialog.getWindow().getDecorView());
    }
}
