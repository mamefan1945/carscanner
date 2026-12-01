package defpackage;

import android.view.View;
import androidx.drawerlayout.widget.b;
import com.google.android.material.navigation.NavigationView;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w51 extends b {
    public final /* synthetic */ NavigationView a;

    public w51(NavigationView navigationView) {
        this.a = navigationView;
    }

    @Override // androidx.drawerlayout.widget.DrawerLayout.DrawerListener
    public final void onDrawerClosed(View view) {
        NavigationView navigationView = this.a;
        if (view == navigationView) {
            jw0 jw0Var = navigationView.v;
            gw0 gw0Var = jw0Var.a;
            if (gw0Var != null) {
                gw0Var.c(jw0Var.c);
            }
            if (!navigationView.r || navigationView.q == 0) {
                return;
            }
            navigationView.q = 0;
            navigationView.c(navigationView.getWidth(), navigationView.getHeight());
        }
    }

    @Override // androidx.drawerlayout.widget.DrawerLayout.DrawerListener
    public final void onDrawerOpened(View view) {
        NavigationView navigationView = this.a;
        if (view == navigationView) {
            jw0 jw0Var = navigationView.v;
            Objects.requireNonNull(jw0Var);
            view.post(new k2(jw0Var, (byte) 20));
        }
    }
}
