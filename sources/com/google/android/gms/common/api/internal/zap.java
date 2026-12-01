package com.google.android.gms.common.api.internal;

import android.app.PendingIntent;
import android.content.DialogInterface;
import android.content.Intent;
import android.os.Bundle;
import android.os.Looper;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.GoogleApiAvailability;
import defpackage.wk2;
import defpackage.yk2;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class zap extends LifecycleCallback implements DialogInterface.OnCancelListener {
    public final yk2 a;
    protected volatile boolean zaa;
    protected final AtomicReference zab;
    protected final GoogleApiAvailability zac;

    public zap(LifecycleFragment lifecycleFragment, GoogleApiAvailability googleApiAvailability) {
        super(lifecycleFragment);
        this.zab = new AtomicReference(null);
        this.a = new yk2(Looper.getMainLooper(), (byte) 0);
        this.zac = googleApiAvailability;
    }

    @Override // com.google.android.gms.common.api.internal.LifecycleCallback
    public final void onActivityResult(int i, int i2, Intent intent) {
        wk2 wk2Var = (wk2) this.zab.get();
        if (i != 1) {
            if (i == 2) {
                int iIsGooglePlayServicesAvailable = this.zac.isGooglePlayServicesAvailable(getActivity());
                if (iIsGooglePlayServicesAvailable == 0) {
                    this.zab.set(null);
                    zae();
                    return;
                } else {
                    if (wk2Var == null) {
                        return;
                    }
                    if (wk2Var.b.getErrorCode() == 18 && iIsGooglePlayServicesAvailable == 18) {
                        return;
                    }
                }
            }
        } else if (i2 == -1) {
            this.zab.set(null);
            zae();
            return;
        } else if (i2 == 0) {
            if (wk2Var != null) {
                ConnectionResult connectionResult = new ConnectionResult(intent != null ? intent.getIntExtra("<<ResolutionFailureErrorDetail>>", 13) : 13, null, wk2Var.b.toString());
                int i3 = wk2Var.a;
                this.zab.set(null);
                zad(connectionResult, i3);
                return;
            }
            return;
        }
        if (wk2Var != null) {
            ConnectionResult connectionResult2 = wk2Var.b;
            int i4 = wk2Var.a;
            this.zab.set(null);
            zad(connectionResult2, i4);
        }
    }

    @Override // android.content.DialogInterface.OnCancelListener
    public final void onCancel(DialogInterface dialogInterface) {
        ConnectionResult connectionResult = new ConnectionResult(13, null);
        wk2 wk2Var = (wk2) this.zab.get();
        int i = wk2Var == null ? -1 : wk2Var.a;
        this.zab.set(null);
        zad(connectionResult, i);
    }

    @Override // com.google.android.gms.common.api.internal.LifecycleCallback
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        if (bundle != null) {
            this.zab.set(bundle.getBoolean("resolving_error", false) ? new wk2(new ConnectionResult(bundle.getInt("failed_status"), (PendingIntent) bundle.getParcelable("failed_resolution")), bundle.getInt("failed_client_id", -1)) : null);
        }
    }

    @Override // com.google.android.gms.common.api.internal.LifecycleCallback
    public final void onSaveInstanceState(Bundle bundle) {
        super.onSaveInstanceState(bundle);
        wk2 wk2Var = (wk2) this.zab.get();
        if (wk2Var == null) {
            return;
        }
        ConnectionResult connectionResult = wk2Var.b;
        bundle.putBoolean("resolving_error", true);
        bundle.putInt("failed_client_id", wk2Var.a);
        bundle.putInt("failed_status", connectionResult.getErrorCode());
        bundle.putParcelable("failed_resolution", connectionResult.getResolution());
    }

    @Override // com.google.android.gms.common.api.internal.LifecycleCallback
    public void onStart() {
        super.onStart();
        this.zaa = true;
    }

    @Override // com.google.android.gms.common.api.internal.LifecycleCallback
    public void onStop() {
        super.onStop();
        this.zaa = false;
    }

    public abstract void zad(ConnectionResult connectionResult, int i);

    public abstract void zae();

    public final void zaf(ConnectionResult connectionResult, int i) {
        wk2 wk2Var = new wk2(connectionResult, i);
        AtomicReference atomicReference = this.zab;
        while (!atomicReference.compareAndSet(null, wk2Var)) {
            if (atomicReference.get() != null) {
                return;
            }
        }
        this.a.post(new j(this, wk2Var));
    }
}
