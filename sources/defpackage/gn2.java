package defpackage;

import com.google.android.play.core.tasks.zzi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class gn2 implements Runnable {
    private final zzi zza;

    public gn2() {
        this.zza = null;
    }

    @Override // java.lang.Runnable
    public final void run() {
        try {
            zza();
        } catch (Exception e) {
            zzc(e);
        }
    }

    public abstract void zza();

    public final zzi zzb() {
        return this.zza;
    }

    public final void zzc(Exception exc) {
        zzi zziVar = this.zza;
        if (zziVar != null) {
            zziVar.zzd(exc);
        }
    }

    public gn2(zzi zziVar) {
        this.zza = zziVar;
    }
}
