package androidx.navigation.ui;

import android.os.Bundle;
import android.util.Log;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewParent;
import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.widget.Toolbar;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.customview.widget.Openable;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import androidx.navigation.NavOptions;
import androidx.navigation.internal.NavContext;
import androidx.navigation.ui.NavigationUI;
import androidx.profileinstaller.ProfileVerifier;
import com.google.android.material.appbar.CollapsingToolbarLayout;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.navigation.NavigationBarView;
import com.google.android.material.navigation.NavigationView;
import defpackage.b2;
import defpackage.ef1;
import defpackage.ff1;
import defpackage.j1;
import defpackage.lo;
import defpackage.my1;
import defpackage.nj;
import defpackage.o2;
import defpackage.q51;
import defpackage.s32;
import defpackage.s51;
import defpackage.t51;
import defpackage.u31;
import defpackage.u51;
import defpackage.v51;
import defpackage.x2;
import defpackage.x31;
import java.lang.ref.WeakReference;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NavigationUI {
    public static final NavigationUI INSTANCE = new NavigationUI();

    private NavigationUI() {
    }

    public static final boolean a(int i, NavDestination navDestination) {
        NavDestination.Companion.getClass();
        Iterator it = u31.b(navDestination).iterator();
        while (it.hasNext()) {
            if (((NavDestination) it.next()).getId() == i) {
                return true;
            }
        }
        return false;
    }

    public static final BottomSheetBehavior<?> findBottomSheetBehavior(View view) {
        view.getClass();
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        if (layoutParams instanceof CoordinatorLayout.LayoutParams) {
            CoordinatorLayout.Behavior behavior = ((CoordinatorLayout.LayoutParams) layoutParams).getBehavior();
            if (behavior instanceof BottomSheetBehavior) {
                return (BottomSheetBehavior) behavior;
            }
            return null;
        }
        Object parent = view.getParent();
        if (parent instanceof View) {
            return findBottomSheetBehavior((View) parent);
        }
        return null;
    }

    public static final boolean navigateUp(NavController navController, AppBarConfiguration appBarConfiguration) {
        navController.getClass();
        appBarConfiguration.getClass();
        Openable openableLayout = appBarConfiguration.getOpenableLayout();
        NavDestination currentDestination = navController.getCurrentDestination();
        if (openableLayout != null && currentDestination != null && appBarConfiguration.isTopLevelDestination(currentDestination)) {
            openableLayout.open();
            return true;
        }
        if (navController.navigateUp()) {
            return true;
        }
        AppBarConfiguration.OnNavigateUpListener fallbackOnNavigateUpListener = appBarConfiguration.getFallbackOnNavigateUpListener();
        if (fallbackOnNavigateUpListener != null) {
            return fallbackOnNavigateUpListener.onNavigateUp();
        }
        return false;
    }

    public static final boolean onNavDestinationSelected(MenuItem menuItem, NavController navController, boolean z) {
        int i;
        int i2;
        int i3;
        int i4;
        int id;
        menuItem.getClass();
        navController.getClass();
        if (z) {
            my1.k("Leave the saveState parameter out entirely to use the non-experimental version of this API, which saves the state by default");
            return false;
        }
        NavDestination currentDestination = navController.getCurrentDestination();
        currentDestination.getClass();
        NavGraph parent = currentDestination.getParent();
        parent.getClass();
        if (parent.findNode(menuItem.getItemId()) instanceof x2) {
            i = ef1.nav_default_enter_anim;
            i2 = ef1.nav_default_exit_anim;
            i3 = ef1.nav_default_pop_enter_anim;
            i4 = ef1.nav_default_pop_exit_anim;
        } else {
            i = ff1.nav_default_enter_anim;
            i2 = ff1.nav_default_exit_anim;
            i3 = ff1.nav_default_pop_enter_anim;
            i4 = ff1.nav_default_pop_exit_anim;
        }
        int i5 = i;
        int i6 = i2;
        int i7 = i3;
        int i8 = i4;
        if ((menuItem.getOrder() & ProfileVerifier.CompilationStatus.RESULT_CODE_ERROR_CANT_WRITE_PROFILE_VERIFICATION_RESULT_CACHE_FILE) == 0) {
            x31 x31Var = NavGraph.Companion;
            NavGraph graph = navController.getGraph();
            x31Var.getClass();
            id = x31.a(graph).getId();
        } else {
            id = -1;
        }
        try {
            navController.navigate(menuItem.getItemId(), (Bundle) null, new NavOptions(true, false, id, false, false, i5, i6, i7, i8));
            NavDestination currentDestination2 = navController.getCurrentDestination();
            return currentDestination2 != null && a(menuItem.getItemId(), currentDestination2);
        } catch (IllegalArgumentException e) {
            u31 u31Var = NavDestination.Companion;
            NavContext navContext = new NavContext(navController.getContext());
            int itemId = menuItem.getItemId();
            u31Var.getClass();
            StringBuilder sbV = b2.v("Ignoring onNavDestinationSelected for MenuItem ", u31.a(navContext, itemId), " as it cannot be found from the current destination ");
            sbV.append(navController.getCurrentDestination());
            Log.i("NavigationUI", sbV.toString(), e);
            return false;
        }
    }

    public static final void setupActionBarWithNavController(AppCompatActivity appCompatActivity, NavController navController, Openable openable) {
        appCompatActivity.getClass();
        navController.getClass();
        setupActionBarWithNavController(appCompatActivity, navController, new AppBarConfiguration.Builder(navController.getGraph()).setOpenableLayout(openable).build());
    }

    public static final void setupWithNavController(final NavigationView navigationView, final NavController navController, final boolean z) {
        navigationView.getClass();
        navController.getClass();
        if (z) {
            my1.k("Leave the saveState parameter out entirely to use the non-experimental version of this API, which saves the state by default");
        } else {
            navigationView.setNavigationItemSelectedListener(new NavigationView.OnNavigationItemSelectedListener() { // from class: r51
                @Override // com.google.android.material.navigation.NavigationView.OnNavigationItemSelectedListener
                public final boolean onNavigationItemSelected(MenuItem menuItem) {
                    NavigationUI navigationUI = NavigationUI.INSTANCE;
                    menuItem.getClass();
                    boolean zOnNavDestinationSelected = NavigationUI.onNavDestinationSelected(menuItem, navController, z);
                    if (zOnNavDestinationSelected) {
                        NavigationView navigationView2 = navigationView;
                        ViewParent parent = navigationView2.getParent();
                        if (parent instanceof Openable) {
                            ((Openable) parent).close();
                            return zOnNavDestinationSelected;
                        }
                        BottomSheetBehavior<?> bottomSheetBehaviorFindBottomSheetBehavior = NavigationUI.findBottomSheetBehavior(navigationView2);
                        if (bottomSheetBehaviorFindBottomSheetBehavior != null) {
                            bottomSheetBehaviorFindBottomSheetBehavior.setState(5);
                        }
                    }
                    return zOnNavDestinationSelected;
                }
            });
            navController.addOnDestinationChangedListener(new u51(new WeakReference(navigationView), navController));
        }
    }

    public static final void setupActionBarWithNavController(AppCompatActivity appCompatActivity, NavController navController) {
        appCompatActivity.getClass();
        navController.getClass();
        setupActionBarWithNavController(appCompatActivity, navController, new AppBarConfiguration.Builder(navController.getGraph()).build());
    }

    public static final void setupActionBarWithNavController(AppCompatActivity appCompatActivity, NavController navController, AppBarConfiguration appBarConfiguration) {
        appCompatActivity.getClass();
        navController.getClass();
        appBarConfiguration.getClass();
        navController.addOnDestinationChangedListener(new j1(appCompatActivity, appBarConfiguration));
    }

    public static final void setupWithNavController(Toolbar toolbar, NavController navController) {
        toolbar.getClass();
        navController.getClass();
        setupWithNavController(toolbar, navController, new AppBarConfiguration.Builder(navController.getGraph()).build());
    }

    public static final void setupWithNavController(Toolbar toolbar, NavController navController, AppBarConfiguration appBarConfiguration) {
        toolbar.getClass();
        navController.getClass();
        appBarConfiguration.getClass();
        navController.addOnDestinationChangedListener(new s32(toolbar, appBarConfiguration));
        toolbar.setNavigationOnClickListener(new q51(navController, appBarConfiguration, (byte) 0));
    }

    public static final void setupWithNavController(CollapsingToolbarLayout collapsingToolbarLayout, Toolbar toolbar, NavController navController, Openable openable) {
        collapsingToolbarLayout.getClass();
        toolbar.getClass();
        navController.getClass();
        setupWithNavController(collapsingToolbarLayout, toolbar, navController, new AppBarConfiguration.Builder(navController.getGraph()).setOpenableLayout(openable).build());
    }

    public static final void setupWithNavController(CollapsingToolbarLayout collapsingToolbarLayout, Toolbar toolbar, NavController navController) {
        collapsingToolbarLayout.getClass();
        toolbar.getClass();
        navController.getClass();
        setupWithNavController(collapsingToolbarLayout, toolbar, navController, new AppBarConfiguration.Builder(navController.getGraph()).build());
    }

    public static final void setupWithNavController(CollapsingToolbarLayout collapsingToolbarLayout, Toolbar toolbar, NavController navController, AppBarConfiguration appBarConfiguration) {
        collapsingToolbarLayout.getClass();
        toolbar.getClass();
        navController.getClass();
        appBarConfiguration.getClass();
        navController.addOnDestinationChangedListener(new lo(collapsingToolbarLayout, toolbar, appBarConfiguration));
        toolbar.setNavigationOnClickListener(new q51(navController, appBarConfiguration, (byte) 1));
    }

    public static final boolean navigateUp(NavController navController, Openable openable) {
        navController.getClass();
        return navigateUp(navController, new AppBarConfiguration.Builder(navController.getGraph()).setOpenableLayout(openable).build());
    }

    public static final void setupWithNavController(NavigationView navigationView, NavController navController) {
        navigationView.getClass();
        navController.getClass();
        navigationView.setNavigationItemSelectedListener(new nj(navController, navigationView, (byte) 1));
        navController.addOnDestinationChangedListener(new t51(new WeakReference(navigationView), navController));
    }

    public static final void setupWithNavController(Toolbar toolbar, NavController navController, Openable openable) {
        toolbar.getClass();
        navController.getClass();
        setupWithNavController(toolbar, navController, new AppBarConfiguration.Builder(navController.getGraph()).setOpenableLayout(openable).build());
    }

    public static final void setupWithNavController(NavigationBarView navigationBarView, NavController navController) {
        navigationBarView.getClass();
        navController.getClass();
        navigationBarView.setOnItemSelectedListener(new o2(navController, (byte) 11));
        navController.addOnDestinationChangedListener(new v51(new WeakReference(navigationBarView), navController));
    }

    public static final void setupWithNavController(NavigationBarView navigationBarView, final NavController navController, final boolean z) {
        navigationBarView.getClass();
        navController.getClass();
        if (!z) {
            navigationBarView.setOnItemSelectedListener(new NavigationBarView.OnItemSelectedListener() { // from class: p51
                @Override // com.google.android.material.navigation.NavigationBarView.OnItemSelectedListener
                public final boolean onNavigationItemSelected(MenuItem menuItem) {
                    NavigationUI navigationUI = NavigationUI.INSTANCE;
                    menuItem.getClass();
                    return NavigationUI.onNavDestinationSelected(menuItem, navController, z);
                }
            });
            navController.addOnDestinationChangedListener(new s51(new WeakReference(navigationBarView), navController));
        } else {
            my1.k("Leave the saveState parameter out entirely to use the non-experimental version of this API, which saves the state by default");
        }
    }

    public static final boolean onNavDestinationSelected(MenuItem menuItem, NavController navController) {
        int i;
        int i2;
        int i3;
        int i4;
        int id;
        boolean z;
        menuItem.getClass();
        navController.getClass();
        NavDestination currentDestination = navController.getCurrentDestination();
        currentDestination.getClass();
        NavGraph parent = currentDestination.getParent();
        parent.getClass();
        if (parent.findNode(menuItem.getItemId()) instanceof x2) {
            i = ef1.nav_default_enter_anim;
            i2 = ef1.nav_default_exit_anim;
            i3 = ef1.nav_default_pop_enter_anim;
            i4 = ef1.nav_default_pop_exit_anim;
        } else {
            i = ff1.nav_default_enter_anim;
            i2 = ff1.nav_default_exit_anim;
            i3 = ff1.nav_default_pop_enter_anim;
            i4 = ff1.nav_default_pop_exit_anim;
        }
        int i5 = i;
        int i6 = i2;
        int i7 = i3;
        int i8 = i4;
        if ((menuItem.getOrder() & ProfileVerifier.CompilationStatus.RESULT_CODE_ERROR_CANT_WRITE_PROFILE_VERIFICATION_RESULT_CACHE_FILE) == 0) {
            x31 x31Var = NavGraph.Companion;
            NavGraph graph = navController.getGraph();
            x31Var.getClass();
            id = x31.a(graph).getId();
            z = true;
        } else {
            id = -1;
            z = false;
        }
        try {
            navController.navigate(menuItem.getItemId(), (Bundle) null, new NavOptions(true, true, id, false, z, i5, i6, i7, i8));
            NavDestination currentDestination2 = navController.getCurrentDestination();
            return currentDestination2 != null && a(menuItem.getItemId(), currentDestination2);
        } catch (IllegalArgumentException e) {
            u31 u31Var = NavDestination.Companion;
            NavContext navContext = new NavContext(navController.getContext());
            int itemId = menuItem.getItemId();
            u31Var.getClass();
            StringBuilder sbV = b2.v("Ignoring onNavDestinationSelected for MenuItem ", u31.a(navContext, itemId), " as it cannot be found from the current destination ");
            sbV.append(navController.getCurrentDestination());
            Log.i("NavigationUI", sbV.toString(), e);
            return false;
        }
    }
}
