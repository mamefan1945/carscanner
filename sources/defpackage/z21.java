package defpackage;

import androidx.navigation.NavController;
import androidx.navigation.NavInflater;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class z21 implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ NavController b;

    public /* synthetic */ z21(NavController navController, byte b) {
        this.a = b;
        this.b = navController;
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0021  */
    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        boolean z;
        byte b = this.a;
        NavController navController = this.b;
        switch (b) {
            case 0:
                c31 c31Var = navController.g;
                if (navController.h) {
                    z = navController.a() > 1;
                }
                c31Var.setEnabled(z);
                return w82.INSTANCE;
            default:
                return new NavInflater(navController.a, navController.b.t);
        }
    }
}
