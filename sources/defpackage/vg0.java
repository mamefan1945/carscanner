package defpackage;

import android.content.Context;
import android.os.Looper;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.internal.ConnectionCallbacks;
import com.google.android.gms.common.api.internal.OnConnectionFailedListener;
import java.util.Collections;
import java.util.Iterator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class vg0 extends ne implements Api.Client {
    public static volatile d70 C;
    public final Set B;

    public vg0(Context context, Looper looper, int i, xq2 xq2Var, ConnectionCallbacks connectionCallbacks, OnConnectionFailedListener onConnectionFailedListener) {
        mj3 mj3Var;
        synchronized (mj3.g) {
            try {
                mj3 mj3Var2 = mj3.h;
                if (mj3Var2 == null) {
                    mj3Var2 = new mj3(context.getApplicationContext(), context.getMainLooper());
                    mj3.h = mj3Var2;
                }
                mj3Var = mj3Var2;
            } catch (Throwable th) {
                throw th;
            }
        }
        GoogleApiAvailability googleApiAvailability = GoogleApiAvailability.getInstance();
        e03.g(connectionCallbacks);
        e03.g(onConnectionFailedListener);
        super(context, looper, mj3Var, googleApiAvailability, i, new k11(connectionCallbacks, (byte) 19), new k11(onConnectionFailedListener, (byte) 20), (String) xq2Var.d);
        Set set = (Set) xq2Var.b;
        Iterator it = set.iterator();
        while (it.hasNext()) {
            if (!set.contains((Scope) it.next())) {
                my1.k("Expanding scopes is not permitted, use implied scopes instead");
                throw null;
            }
        }
        this.B = set;
    }

    @Override // com.google.android.gms.common.api.Api.Client
    public final Feature[] getRequiredFeatures() {
        return new Feature[0];
    }

    @Override // com.google.android.gms.common.api.Api.Client
    public final Set getScopesForConnectionlessNonSignIn() {
        return requiresSignIn() ? this.B : Collections.EMPTY_SET;
    }
}
