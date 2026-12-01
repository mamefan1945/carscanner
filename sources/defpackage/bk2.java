package defpackage;

import android.accounts.Account;
import android.content.Context;
import android.os.Bundle;
import android.os.Handler;
import android.os.Parcel;
import android.os.RemoteException;
import android.text.TextUtils;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.internal.zabk;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import org.json.JSONException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bk2 extends wj2 implements GoogleApiClient.ConnectionCallbacks, GoogleApiClient.OnConnectionFailedListener {
    public static final Api.AbstractClientBuilder i = fk2.zac;
    public final Context b;
    public final Handler c;
    public final Api.AbstractClientBuilder d;
    public final Set e;
    public final xq2 f;
    public hk2 g;
    public pj2 h;

    public bk2(Context context, yk2 yk2Var, xq2 xq2Var) {
        super("com.google.android.gms.signin.internal.ISignInCallbacks", (byte) 0);
        this.b = context;
        this.c = yk2Var;
        this.f = xq2Var;
        this.e = (Set) xq2Var.a;
        this.d = i;
    }

    @Override // com.google.android.gms.common.api.internal.ConnectionCallbacks
    public final void onConnected(Bundle bundle) {
        GoogleSignInAccount googleSignInAccountA;
        jv1 jv1Var = (jv1) this.g;
        jv1Var.getClass();
        boolean z = false;
        try {
            jv1Var.E.getClass();
            Account account = new Account("<<default account>>", "com.google");
            if ("<<default account>>".equals(account.name)) {
                Context context = jv1Var.h;
                ReentrantLock reentrantLock = ey1.c;
                e03.g(context);
                ReentrantLock reentrantLock2 = ey1.c;
                reentrantLock2.lock();
                try {
                    ey1 ey1Var = ey1.d;
                    if (ey1Var == null) {
                        ey1Var = new ey1(context.getApplicationContext());
                        ey1.d = ey1Var;
                    }
                    reentrantLock2.unlock();
                    String strA = ey1Var.a("defaultGoogleSignInAccount");
                    if (!TextUtils.isEmpty(strA)) {
                        StringBuilder sb = new StringBuilder(20 + String.valueOf(strA).length());
                        sb.append("googleSignInAccount:");
                        sb.append(strA);
                        String strA2 = ey1Var.a(sb.toString());
                        if (strA2 != null) {
                            try {
                                googleSignInAccountA = GoogleSignInAccount.a(strA2);
                            } catch (JSONException unused) {
                                googleSignInAccountA = null;
                            }
                        }
                    }
                    googleSignInAccountA = null;
                } catch (Throwable th) {
                    reentrantLock2.unlock();
                    throw th;
                }
            } else {
                googleSignInAccountA = null;
            }
            Integer num = jv1Var.G;
            e03.g(num);
            el2 el2Var = new el2(2, account, num.intValue(), googleSignInAccountA);
            jk2 jk2Var = (jk2) jv1Var.d();
            pk2 pk2Var = new pk2(1, el2Var);
            Parcel parcelObtain = Parcel.obtain();
            parcelObtain.writeInterfaceToken(jk2Var.c);
            int i2 = vj2.a;
            parcelObtain.writeInt(1);
            pk2Var.writeToParcel(parcelObtain, 0);
            parcelObtain.writeStrongBinder(this);
            Parcel parcelObtain2 = Parcel.obtain();
            try {
                jk2Var.b.transact(12, parcelObtain, parcelObtain2, 0);
                parcelObtain2.readException();
            } finally {
                parcelObtain.recycle();
                parcelObtain2.recycle();
            }
        } catch (RemoteException e) {
            Log.w("SignInClientImpl", "Remote service probably died when signIn is called");
            try {
                this.c.post(new w23(this, new vk2(1, new ConnectionResult(8, null), null), (byte) 18, z));
            } catch (RemoteException unused2) {
                Log.wtf("SignInClientImpl", "ISignInCallbacks#onSignInComplete should be executed from the same process, unexpected RemoteException.", e);
            }
        }
    }

    @Override // com.google.android.gms.common.api.internal.OnConnectionFailedListener
    public final void onConnectionFailed(ConnectionResult connectionResult) {
        this.h.a(connectionResult);
    }

    @Override // com.google.android.gms.common.api.internal.ConnectionCallbacks
    public final void onConnectionSuspended(int i2) {
        pj2 pj2Var = this.h;
        zabk zabkVar = (zabk) pj2Var.f.j.get(pj2Var.b);
        if (zabkVar != null) {
            if (zabkVar.i) {
                zabkVar.zab(new ConnectionResult(17));
            } else {
                zabkVar.onConnectionSuspended(i2);
            }
        }
    }
}
