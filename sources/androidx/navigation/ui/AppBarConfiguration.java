package androidx.navigation.ui;

import android.view.Menu;
import androidx.customview.widget.Openable;
import androidx.drawerlayout.widget.DrawerLayout;
import androidx.navigation.NavDestination;
import androidx.navigation.NavGraph;
import defpackage.u31;
import defpackage.x31;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AppBarConfiguration {
    public final Set a;
    public final Openable b;
    public final OnNavigateUpListener c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnNavigateUpListener {
        boolean onNavigateUp();
    }

    public AppBarConfiguration(HashSet hashSet, Openable openable, OnNavigateUpListener onNavigateUpListener) {
        this.a = hashSet;
        this.b = openable;
        this.c = onNavigateUpListener;
    }

    public final DrawerLayout getDrawerLayout() {
        Openable openable = this.b;
        if (openable instanceof DrawerLayout) {
            return (DrawerLayout) openable;
        }
        return null;
    }

    public final OnNavigateUpListener getFallbackOnNavigateUpListener() {
        return this.c;
    }

    public final Openable getOpenableLayout() {
        return this.b;
    }

    public final Set<Integer> getTopLevelDestinations() {
        return this.a;
    }

    public final boolean isTopLevelDestination(NavDestination navDestination) {
        navDestination.getClass();
        NavDestination.Companion.getClass();
        for (NavDestination navDestination2 : u31.b(navDestination)) {
            if (this.a.contains(Integer.valueOf(navDestination2.getId()))) {
                if (navDestination2 instanceof NavGraph) {
                    int id = navDestination.getId();
                    NavGraph.Companion.getClass();
                    if (id == x31.a((NavGraph) navDestination2).getId()) {
                    }
                }
                return true;
            }
        }
        return false;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final HashSet a;
        public Openable b;
        public OnNavigateUpListener c;

        public Builder(Menu menu) {
            menu.getClass();
            this.a = new HashSet();
            int size = menu.size();
            for (int i = 0; i < size; i++) {
                this.a.add(Integer.valueOf(menu.getItem(i).getItemId()));
            }
        }

        public final AppBarConfiguration build() {
            return new AppBarConfiguration(this.a, this.b, this.c);
        }

        public final Builder setDrawerLayout(DrawerLayout drawerLayout) {
            this.b = drawerLayout;
            return this;
        }

        public final Builder setFallbackOnNavigateUpListener(OnNavigateUpListener onNavigateUpListener) {
            this.c = onNavigateUpListener;
            return this;
        }

        public final Builder setOpenableLayout(Openable openable) {
            this.b = openable;
            return this;
        }

        public Builder(NavGraph navGraph) {
            navGraph.getClass();
            HashSet hashSet = new HashSet();
            this.a = hashSet;
            NavGraph.Companion.getClass();
            hashSet.add(Integer.valueOf(x31.a(navGraph).getId()));
        }

        public Builder(int... iArr) {
            iArr.getClass();
            this.a = new HashSet();
            for (int i : iArr) {
                this.a.add(Integer.valueOf(i));
            }
        }

        public Builder(Set<Integer> set) {
            set.getClass();
            HashSet hashSet = new HashSet();
            this.a = hashSet;
            hashSet.addAll(set);
        }
    }
}
