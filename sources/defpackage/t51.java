package defpackage;

import android.os.Bundle;
import android.view.Menu;
import android.view.MenuItem;
import androidx.navigation.NavController;
import androidx.navigation.NavDestination;
import androidx.navigation.ui.NavigationUI;
import com.google.android.material.navigation.NavigationView;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t51 implements NavController.OnDestinationChangedListener {
    public final /* synthetic */ WeakReference a;
    public final /* synthetic */ NavController b;

    public t51(WeakReference weakReference, NavController navController) {
        this.a = weakReference;
        this.b = navController;
    }

    @Override // androidx.navigation.NavController.OnDestinationChangedListener
    public final void onDestinationChanged(NavController navController, NavDestination navDestination, Bundle bundle) {
        navController.getClass();
        navDestination.getClass();
        NavigationView navigationView = (NavigationView) this.a.get();
        if (navigationView == null) {
            this.b.removeOnDestinationChangedListener(this);
            return;
        }
        if (navDestination instanceof wy) {
            return;
        }
        Menu menu = navigationView.getMenu();
        menu.getClass();
        int size = menu.size();
        for (int i = 0; i < size; i++) {
            MenuItem item = menu.getItem(i);
            item.setChecked(NavigationUI.a(item.getItemId(), navDestination));
        }
    }
}
