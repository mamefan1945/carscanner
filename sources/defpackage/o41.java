package defpackage;

import android.view.View;
import androidx.navigation.NavController;
import kotlin.sequences.Sequence;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o41 {
    public static final o41 INSTANCE = new o41();

    public static final NavController a(View view) {
        view.getClass();
        INSTANCE.getClass();
        Sequence sequenceG = ts1.G(view, new v2((byte) 26));
        v2 v2Var = new v2((byte) 27);
        sequenceG.getClass();
        j90 j90Var = new j90(new zx(new a12(sequenceG, v2Var, (byte) 1), new vs1((byte) 0)));
        NavController navController = (NavController) (!j90Var.hasNext() ? null : j90Var.next());
        if (navController != null) {
            return navController;
        }
        t31.a(view, "View ", " does not have a NavController set");
        return null;
    }
}
