package com.google.android.play.core.review;

import android.content.Context;
import android.content.Intent;
import android.os.IBinder;
import android.os.IInterface;
import com.google.android.play.core.tasks.Task;
import com.google.android.play.core.tasks.Tasks;
import defpackage.bm2;
import defpackage.im2;
import defpackage.up2;
import defpackage.xl2;
import defpackage.xo2;
import defpackage.y03;
import defpackage.zm2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zzi {
    private static final zm2 zzb = new zm2("ReviewService");
    up2 zza;
    private final String zzc;

    public zzi(Context context) {
        this.zzc = context.getPackageName();
        if (y03.a(context)) {
            this.zza = new up2(context, zzb, "com.google.android.finsky.inappreviewservice.InAppReviewService", new Intent("com.google.android.finsky.BIND_IN_APP_REVIEW_SERVICE").setPackage("com.android.vending"), new xo2() { // from class: com.google.android.play.core.review.zze
                @Override // defpackage.xo2
                public final Object zza(IBinder iBinder) {
                    int i = bm2.a;
                    if (iBinder == null) {
                        return null;
                    }
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.play.core.inappreview.protocol.IInAppReviewService");
                    return iInterfaceQueryLocalInterface instanceof im2 ? (im2) iInterfaceQueryLocalInterface : new xl2(iBinder, "com.google.android.play.core.inappreview.protocol.IInAppReviewService", (byte) 6);
                }
            });
        }
    }

    public final Task zzb() {
        zm2 zm2Var = zzb;
        zm2Var.d("requestInAppReview (%s)", this.zzc);
        if (this.zza == null) {
            zm2Var.b("Play Store app is either not installed or not the official version", new Object[0]);
            return Tasks.zza(new ReviewException(-1));
        }
        com.google.android.play.core.tasks.zzi zziVar = new com.google.android.play.core.tasks.zzi();
        this.zza.b(new zzf(this, zziVar, zziVar), zziVar);
        return zziVar.zza();
    }
}
