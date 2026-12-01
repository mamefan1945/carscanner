package com.google.android.gms.ads.internal.util;

import android.content.Context;
import androidx.work.Configuration;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.ListenableWorker;
import androidx.work.NetworkType;
import androidx.work.OneTimeWorkRequest;
import androidx.work.WorkManager;
import com.google.android.gms.ads.internal.offline.buffering.OfflineNotificationPoster;
import com.google.android.gms.ads.internal.offline.buffering.OfflinePingSender;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.ir2;
import defpackage.li3;
import defpackage.m81;
import defpackage.ol2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class WorkManagerUtil extends ir2 {
    public WorkManagerUtil() {
        super("com.google.android.gms.ads.internal.util.IWorkManagerUtil", (byte) 2);
    }

    @Override // defpackage.ir2
    public final void zze(IObjectWrapper iObjectWrapper) {
        Context context = (Context) m81.l1(iObjectWrapper);
        try {
            WorkManager.initialize(context.getApplicationContext(), new Configuration.Builder().build());
        } catch (IllegalStateException unused) {
        }
        try {
            WorkManager workManager = WorkManager.getInstance(context);
            workManager.cancelAllWorkByTag("offline_ping_sender_work");
            workManager.enqueue(new OneTimeWorkRequest.Builder((Class<? extends ListenableWorker>) OfflinePingSender.class).setConstraints(new Constraints.Builder().setRequiredNetworkType(NetworkType.CONNECTED).build()).addTag("offline_ping_sender_work").build());
        } catch (IllegalStateException e) {
            li3.f("Failed to instantiate WorkManager.", e);
        }
    }

    @Override // defpackage.ir2
    public final boolean zzf(IObjectWrapper iObjectWrapper, String str, String str2) {
        return zzg(iObjectWrapper, new ol2(str, str2, ""));
    }

    @Override // defpackage.ir2
    public final boolean zzg(IObjectWrapper iObjectWrapper, ol2 ol2Var) {
        Context context = (Context) m81.l1(iObjectWrapper);
        try {
            WorkManager.initialize(context.getApplicationContext(), new Configuration.Builder().build());
        } catch (IllegalStateException unused) {
        }
        Constraints constraintsBuild = new Constraints.Builder().setRequiredNetworkType(NetworkType.CONNECTED).build();
        try {
            WorkManager.getInstance(context).enqueue(new OneTimeWorkRequest.Builder((Class<? extends ListenableWorker>) OfflineNotificationPoster.class).setConstraints(constraintsBuild).setInputData(new Data.Builder().putString("uri", ol2Var.zza).putString("gws_query_id", ol2Var.zzb).putString("image_url", ol2Var.zzc).build()).addTag("offline_notification_work").build());
            return true;
        } catch (IllegalStateException e) {
            li3.f("Failed to instantiate WorkManager.", e);
            return false;
        }
    }
}
