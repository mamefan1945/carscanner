package com.google.android.play.core.review;

import android.os.Bundle;
import defpackage.om2;
import defpackage.up2;
import defpackage.zm2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class zzg extends om2 {
    final zm2 zza;
    final com.google.android.play.core.tasks.zzi zzb;
    final /* synthetic */ zzi zzc;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public zzg(zzi zziVar, zm2 zm2Var, com.google.android.play.core.tasks.zzi zziVar2) {
        super("com.google.android.play.core.inappreview.protocol.IInAppReviewServiceCallback");
        this.zzc = zziVar;
        this.zza = zm2Var;
        this.zzb = zziVar2;
    }

    @Override // defpackage.om2
    public void zzb(Bundle bundle) {
        up2 up2Var = this.zzc.zza;
        if (up2Var != null) {
            up2Var.c(this.zzb);
        }
        this.zza.d("onGetLaunchReviewFlowInfo", new Object[0]);
    }
}
