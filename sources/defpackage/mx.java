package defpackage;

import android.util.Log;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.f0;
import androidx.fragment.app.g;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class mx implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ f0 b;
    public final /* synthetic */ g c;

    public /* synthetic */ mx(f0 f0Var, g gVar, byte b) {
        this.a = b;
        this.b = f0Var;
        this.c = gVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        g gVar = this.c;
        f0 f0Var = this.b;
        switch (b) {
            case 0:
                if (FragmentManager.isLoggingEnabled(2)) {
                    Log.v(FragmentManager.TAG, "Transition for operation " + f0Var + " has completed");
                }
                f0Var.c(gVar);
                break;
            default:
                if (FragmentManager.isLoggingEnabled(2)) {
                    Log.v(FragmentManager.TAG, "Transition for operation " + f0Var + " has completed");
                }
                f0Var.c(gVar);
                break;
        }
    }
}
