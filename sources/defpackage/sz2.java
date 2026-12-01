package defpackage;

import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class sz2 {
    public final IntentFilter a;
    public final Context b;
    protected final zm2 zza;
    protected final Set zzb = new HashSet();
    public t8 c = null;
    public volatile boolean d = false;

    public sz2(zm2 zm2Var, IntentFilter intentFilter, Context context) {
        this.zza = zm2Var;
        this.a = intentFilter;
        Context applicationContext = context.getApplicationContext();
        this.b = applicationContext != null ? applicationContext : context;
    }

    public abstract void a(Intent intent);

    public final void b() {
        t8 t8Var;
        if ((this.d || !this.zzb.isEmpty()) && this.c == null) {
            t8 t8Var2 = new t8(this, (byte) 3);
            this.c = t8Var2;
            this.b.registerReceiver(t8Var2, this.a);
        }
        if (this.d || !this.zzb.isEmpty() || (t8Var = this.c) == null) {
            return;
        }
        this.b.unregisterReceiver(t8Var);
        this.c = null;
    }

    public final synchronized void c(boolean z) {
        this.d = z;
        b();
    }
}
