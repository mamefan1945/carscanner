package com.google.android.gms.ads;

import android.app.Activity;
import android.content.Intent;
import android.content.res.Configuration;
import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import android.view.View;
import android.view.ViewGroup;
import defpackage.dm2;
import defpackage.is2;
import defpackage.jx2;
import defpackage.li3;
import defpackage.lx2;
import defpackage.m81;
import defpackage.sq2;
import defpackage.xq2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AdActivity extends Activity {
    public static final String CLASS_NAME = "com.google.android.gms.ads.AdActivity";
    public lx2 a;

    public final void a() {
        lx2 lx2Var = this.a;
        if (lx2Var != null) {
            try {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 9);
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
    }

    @Override // android.app.Activity
    public final void onActivityResult(int i, int i2, Intent intent) {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                Parcel parcelI1 = jx2Var.i1();
                parcelI1.writeInt(i);
                parcelI1.writeInt(i2);
                sq2.c(parcelI1, intent);
                jx2Var.n1(parcelI1, 12);
            }
        } catch (Exception e) {
            li3.g("#007 Could not call remote method.", e);
        }
        super.onActivityResult(i, i2, intent);
    }

    @Override // android.app.Activity
    public final void onBackPressed() {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                Parcel parcelM1 = jx2Var.m1(jx2Var.i1(), 11);
                ClassLoader classLoader = sq2.a;
                boolean z = parcelM1.readInt() != 0;
                parcelM1.recycle();
                if (!z) {
                    return;
                }
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        super.onBackPressed();
        try {
            lx2 lx2Var2 = this.a;
            if (lx2Var2 != null) {
                jx2 jx2Var2 = (jx2) lx2Var2;
                jx2Var2.n1(jx2Var2.i1(), 10);
            }
        } catch (RemoteException e2) {
            li3.g("#007 Could not call remote method.", e2);
        }
    }

    @Override // android.app.Activity, android.content.ComponentCallbacks
    public final void onConfigurationChanged(Configuration configuration) {
        super.onConfigurationChanged(configuration);
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                m81 m81Var = new m81(configuration);
                jx2 jx2Var = (jx2) lx2Var;
                Parcel parcelI1 = jx2Var.i1();
                sq2.e(parcelI1, m81Var);
                jx2Var.n1(parcelI1, 13);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // android.app.Activity
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        xq2 xq2Var = is2.e.b;
        xq2Var.getClass();
        dm2 dm2Var = new dm2(xq2Var, this);
        Intent intent = getIntent();
        boolean booleanExtra = false;
        if (intent.hasExtra("com.google.android.gms.ads.internal.overlay.useClientJar")) {
            booleanExtra = intent.getBooleanExtra("com.google.android.gms.ads.internal.overlay.useClientJar", false);
        } else {
            li3.c("useClientJar flag not found in activity intent extras.");
        }
        lx2 lx2Var = (lx2) dm2Var.d(this, booleanExtra);
        this.a = lx2Var;
        if (lx2Var == null) {
            li3.g("#007 Could not call remote method.", null);
            finish();
            return;
        }
        try {
            jx2 jx2Var = (jx2) lx2Var;
            Parcel parcelI1 = jx2Var.i1();
            sq2.c(parcelI1, bundle);
            jx2Var.n1(parcelI1, 1);
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
    }

    @Override // android.app.Activity
    public final void onDestroy() {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 8);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        super.onDestroy();
    }

    @Override // android.app.Activity
    public final void onPause() {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 5);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
        super.onPause();
    }

    @Override // android.app.Activity
    public final void onRequestPermissionsResult(int i, String[] strArr, int[] iArr) {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                Parcel parcelI1 = jx2Var.i1();
                parcelI1.writeInt(i);
                parcelI1.writeStringArray(strArr);
                parcelI1.writeIntArray(iArr);
                jx2Var.n1(parcelI1, 15);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // android.app.Activity
    public final void onRestart() {
        super.onRestart();
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 2);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
    }

    @Override // android.app.Activity
    public final void onResume() {
        super.onResume();
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 4);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
    }

    @Override // android.app.Activity
    public final void onSaveInstanceState(Bundle bundle) {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                Parcel parcelI1 = jx2Var.i1();
                sq2.c(parcelI1, bundle);
                Parcel parcelM1 = jx2Var.m1(parcelI1, 6);
                if (parcelM1.readInt() != 0) {
                    bundle.readFromParcel(parcelM1);
                }
                parcelM1.recycle();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
        super.onSaveInstanceState(bundle);
    }

    @Override // android.app.Activity
    public final void onStart() {
        super.onStart();
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 3);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
    }

    @Override // android.app.Activity
    public final void onStop() {
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 7);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            finish();
        }
        super.onStop();
    }

    @Override // android.app.Activity
    public final void onUserLeaveHint() {
        super.onUserLeaveHint();
        try {
            lx2 lx2Var = this.a;
            if (lx2Var != null) {
                jx2 jx2Var = (jx2) lx2Var;
                jx2Var.n1(jx2Var.i1(), 14);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // android.app.Activity
    public final void setContentView(int i) {
        super.setContentView(i);
        a();
    }

    @Override // android.app.Activity
    public final void setContentView(View view) {
        super.setContentView(view);
        a();
    }

    @Override // android.app.Activity
    public final void setContentView(View view, ViewGroup.LayoutParams layoutParams) {
        super.setContentView(view, layoutParams);
        a();
    }
}
