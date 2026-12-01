package com.google.android.play.core.tasks;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
final class zzc implements Runnable {
    final /* synthetic */ Task zza;
    final /* synthetic */ zzd zzb;

    public zzc(zzd zzdVar, Task task) {
        this.zzb = zzdVar;
        this.zza = task;
    }

    @Override // java.lang.Runnable
    public final void run() {
        synchronized (this.zzb.zzb) {
            try {
                zzd zzdVar = this.zzb;
                if (zzdVar.zzc != null) {
                    zzdVar.zzc.onFailure(this.zza.getException());
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
