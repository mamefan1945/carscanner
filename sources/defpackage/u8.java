package defpackage;

import android.content.IntentFilter;
import androidx.appcompat.app.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class u8 {
    public t8 a;
    public final /* synthetic */ e b;

    public u8(e eVar) {
        this.b = eVar;
    }

    public final void a() {
        t8 t8Var = this.a;
        if (t8Var != null) {
            try {
                this.b.k.unregisterReceiver(t8Var);
            } catch (IllegalArgumentException unused) {
            }
            this.a = null;
        }
    }

    public abstract IntentFilter b();

    public abstract int c();

    public abstract void d();

    public final void e() {
        a();
        IntentFilter intentFilterB = b();
        if (intentFilterB.countActions() == 0) {
            return;
        }
        t8 t8Var = this.a;
        if (t8Var == null) {
            t8Var = new t8(this, (byte) 0);
            this.a = t8Var;
        }
        this.b.k.registerReceiver(t8Var, intentFilterB);
    }
}
