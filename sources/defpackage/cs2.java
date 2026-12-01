package defpackage;

import com.google.android.play.core.assetpacks.AssetPackState;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class cs2 implements Runnable {
    public final /* synthetic */ hs2 zza;
    public final /* synthetic */ AssetPackState zzb;

    public /* synthetic */ cs2(hs2 hs2Var, AssetPackState assetPackState) {
        this.zza = hs2Var;
        this.zzb = assetPackState;
    }

    @Override // java.lang.Runnable
    public final void run() {
        hs2 hs2Var = this.zza;
        synchronized (hs2Var) {
            try {
                Iterator it = new HashSet(hs2Var.zzb).iterator();
                if (it.hasNext()) {
                    if (it.next() != null) {
                        throw new ClassCastException();
                    }
                    throw null;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
