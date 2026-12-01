package defpackage;

import android.view.View;
import androidx.navigation.NavController;
import androidx.navigation.ui.AppBarConfiguration;
import androidx.navigation.ui.NavigationUI;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class q51 implements View.OnClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ NavController b;
    public final /* synthetic */ AppBarConfiguration c;

    public /* synthetic */ q51(NavController navController, AppBarConfiguration appBarConfiguration, byte b) {
        this.a = b;
        this.b = navController;
        this.c = appBarConfiguration;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        byte b = this.a;
        AppBarConfiguration appBarConfiguration = this.c;
        NavController navController = this.b;
        switch (b) {
            case 0:
                NavigationUI.navigateUp(navController, appBarConfiguration);
                break;
            default:
                NavigationUI.navigateUp(navController, appBarConfiguration);
                break;
        }
    }
}
