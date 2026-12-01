package com.google.android.play.core.tasks;

import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
final class zzb implements zzg {
    private final Executor zza;
    private final Object zzb = new Object();
    private final OnCompleteListener zzc;

    public zzb(Executor executor, OnCompleteListener onCompleteListener) {
        this.zza = executor;
        this.zzc = onCompleteListener;
    }

    @Override // com.google.android.play.core.tasks.zzg
    public final void zzc(Task task) {
        synchronized (this.zzb) {
            try {
                if (this.zzc == null) {
                    return;
                }
                this.zza.execute(new zza(this, task));
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
