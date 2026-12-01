package com.google.android.gms.common.api.internal;

import android.app.Activity;
import android.app.PendingIntent;
import android.content.Intent;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.api.GoogleApiActivity;
import defpackage.e03;
import defpackage.wk2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j implements Runnable {
    public final wk2 a;
    public final /* synthetic */ zap b;

    public j(zap zapVar, wk2 wk2Var) {
        this.b = zapVar;
        this.a = wk2Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        zap zapVar = this.b;
        if (zapVar.zaa) {
            wk2 wk2Var = this.a;
            ConnectionResult connectionResult = wk2Var.b;
            if (connectionResult.hasResolution()) {
                LifecycleFragment lifecycleFragment = zapVar.mLifecycleFragment;
                Activity activity = zapVar.getActivity();
                PendingIntent resolution = connectionResult.getResolution();
                e03.g(resolution);
                int i = wk2Var.a;
                int i2 = GoogleApiActivity.a;
                Intent intent = new Intent(activity, (Class<?>) GoogleApiActivity.class);
                intent.putExtra("pending_intent", resolution);
                intent.putExtra("failing_client_id", i);
                intent.putExtra("notify_manager", false);
                lifecycleFragment.startActivityForResult(intent, 1);
                return;
            }
            Activity activity2 = zapVar.getActivity();
            int errorCode = connectionResult.getErrorCode();
            GoogleApiAvailability googleApiAvailability = zapVar.zac;
            if (googleApiAvailability.getErrorResolutionIntent(activity2, errorCode, null) != null) {
                googleApiAvailability.zab(zapVar.getActivity(), zapVar.mLifecycleFragment, connectionResult.getErrorCode(), 2, zapVar);
                return;
            }
            if (connectionResult.getErrorCode() == 18) {
                googleApiAvailability.zag(zapVar.getActivity().getApplicationContext(), new i(this, googleApiAvailability.zaf(zapVar.getActivity(), zapVar)));
            } else {
                int i3 = wk2Var.a;
                zapVar.zab.set(null);
                zapVar.zad(connectionResult, i3);
            }
        }
    }
}
