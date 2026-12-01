package com.google.android.play.core.review;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import defpackage.gn2;
import defpackage.im2;
import defpackage.kh3;
import defpackage.lb1;
import defpackage.xl2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
final class zzf extends gn2 {
    final /* synthetic */ com.google.android.play.core.tasks.zzi zza;
    final /* synthetic */ zzi zzb;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public zzf(zzi zziVar, com.google.android.play.core.tasks.zzi zziVar2, com.google.android.play.core.tasks.zzi zziVar3) {
        super(zziVar2);
        this.zzb = zziVar;
        this.zza = zziVar3;
    }

    @Override // defpackage.gn2
    public final void zza() {
        try {
            zzi zziVar = this.zzb;
            im2 im2Var = (im2) zziVar.zza.n;
            String str = zziVar.zzc;
            Bundle bundleA = lb1.a();
            zzi zziVar2 = this.zzb;
            zzh zzhVar = new zzh(zziVar2, this.zza, zziVar2.zzc);
            xl2 xl2Var = (xl2) im2Var;
            Parcel parcelI1 = xl2Var.i1();
            parcelI1.writeString(str);
            int i = kh3.a;
            parcelI1.writeInt(1);
            bundleA.writeToParcel(parcelI1, 0);
            parcelI1.writeStrongBinder(zzhVar);
            xl2Var.k1(parcelI1, 2);
        } catch (RemoteException e) {
            zzi.zzb.c(e, "error requesting in-app review for %s", this.zzb.zzc);
            this.zza.zzd(new RuntimeException(e));
        }
    }
}
