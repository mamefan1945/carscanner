package com.google.android.play.core.tasks;

import java.util.ArrayDeque;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
final class zzh {
    private final Object zza = new Object();
    private Queue zzb;
    private boolean zzc;

    public final void zza(zzg zzgVar) {
        synchronized (this.zza) {
            try {
                Queue arrayDeque = this.zzb;
                if (arrayDeque == null) {
                    arrayDeque = new ArrayDeque();
                    this.zzb = arrayDeque;
                }
                arrayDeque.add(zzgVar);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void zzb(Task task) {
        zzg zzgVar;
        synchronized (this.zza) {
            if (this.zzb != null && !this.zzc) {
                this.zzc = true;
                while (true) {
                    synchronized (this.zza) {
                        try {
                            zzgVar = (zzg) this.zzb.poll();
                            if (zzgVar == null) {
                                this.zzc = false;
                                return;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                    }
                    zzgVar.zzc(task);
                }
            }
        }
    }
}
