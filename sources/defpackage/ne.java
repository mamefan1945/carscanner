package defpackage;

import android.accounts.Account;
import android.content.AttributionSource;
import android.content.Context;
import android.content.Intent;
import android.os.Build;
import android.os.Bundle;
import android.os.DeadObjectException;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Looper;
import android.os.RemoteException;
import android.util.Log;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.GoogleApiAvailabilityLight;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.internal.zabk;
import com.google.android.gms.common.internal.IAccountAccessor;
import java.io.FileDescriptor;
import java.io.PrintWriter;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.Locale;
import java.util.Set;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ne {
    public static final int CONNECT_STATE_CONNECTED = 4;
    public static final int CONNECT_STATE_DISCONNECTED = 1;
    public static final int CONNECT_STATE_DISCONNECTING = 5;
    public static final String DEFAULT_ACCOUNT = "<<default account>>";
    public static final String KEY_PENDING_INTENT = "pendingIntent";
    public int a;
    public long b;
    public long c;
    public int d;
    public long e;
    public r23 g;
    public final Context h;
    public final mj3 i;
    public final lr2 j;
    public ul2 m;
    public IInterface n;
    public k73 p;
    public final ke r;
    public final k11 s;
    public final short t;
    public final String u;
    public volatile String v;
    public volatile gv0 w;
    protected le zzc;
    public static final Feature[] A = new Feature[0];
    public static final String[] GOOGLE_PLUS_REQUIRED_FEATURES = {"service_esmobile", "service_googleme"};
    public volatile String f = null;
    public final Object k = new Object();
    public final Object l = new Object();
    public final ArrayList o = new ArrayList();
    public byte q = 1;
    public ConnectionResult x = null;
    public boolean y = false;
    public volatile df3 z = null;
    protected AtomicInteger zzd = new AtomicInteger(0);

    /* JADX WARN: Multi-variable type inference failed */
    public ne(Context context, Looper looper, mj3 mj3Var, GoogleApiAvailability googleApiAvailability, int i, k11 k11Var, k11 k11Var2, String str) {
        e03.h(context, "Context must not be null");
        this.h = context;
        e03.h(looper, "Looper must not be null");
        this.i = mj3Var;
        e03.h(googleApiAvailability, "API availability must not be null");
        this.j = new lr2(this, looper);
        this.t = i;
        this.r = k11Var;
        this.s = k11Var2;
        this.u = str;
    }

    public IInterface a(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.signin.internal.ISignInService");
        return iInterfaceQueryLocalInterface instanceof jk2 ? (jk2) iInterfaceQueryLocalInterface : new jk2(iBinder, "com.google.android.gms.signin.internal.ISignInService", (byte) 0);
    }

    public Feature[] b() {
        return A;
    }

    public Bundle c() {
        return new Bundle();
    }

    public final void connect(le leVar) {
        e03.h(leVar, "Connection progress callbacks cannot be null.");
        this.zzc = leVar;
        l(2, null);
    }

    public final IInterface d() {
        IInterface iInterface;
        synchronized (this.k) {
            try {
                if (this.q == 5) {
                    throw new DeadObjectException();
                }
                if (!isConnected()) {
                    throw new IllegalStateException("Not connected. Call connect() and wait for onConnected() to be called.");
                }
                iInterface = this.n;
                e03.h(iInterface, "Client is connected but service is null");
            } catch (Throwable th) {
                throw th;
            }
        }
        return iInterface;
    }

    public final void disconnect() {
        this.zzd.incrementAndGet();
        ArrayList arrayList = this.o;
        synchronized (arrayList) {
            try {
                int size = arrayList.size();
                for (int i = 0; i < size; i++) {
                    ((il2) arrayList.get(i)).d();
                }
                arrayList.clear();
            } catch (Throwable th) {
                throw th;
            }
        }
        synchronized (this.l) {
            this.m = null;
        }
        l(1, null);
    }

    public final void dump(String str, FileDescriptor fileDescriptor, PrintWriter printWriter, String[] strArr) {
        byte b;
        IInterface iInterface;
        ul2 ul2Var;
        synchronized (this.k) {
            b = this.q;
            iInterface = this.n;
        }
        synchronized (this.l) {
            ul2Var = this.m;
        }
        printWriter.append((CharSequence) str).append("mConnectState=");
        if (b == 1) {
            printWriter.print("DISCONNECTED");
        } else if (b == 2) {
            printWriter.print("REMOTE_CONNECTING");
        } else if (b == 3) {
            printWriter.print("LOCAL_CONNECTING");
        } else if (b == 4) {
            printWriter.print("CONNECTED");
        } else if (b != 5) {
            printWriter.print("UNKNOWN");
        } else {
            printWriter.print("DISCONNECTING");
        }
        printWriter.append(" mService=");
        if (iInterface == null) {
            printWriter.append("null");
        } else {
            printWriter.append((CharSequence) e()).append("@").append((CharSequence) Integer.toHexString(System.identityHashCode(iInterface.asBinder())));
        }
        printWriter.append(" mServiceBroker=");
        if (ul2Var == null) {
            printWriter.println("null");
        } else {
            printWriter.append("IGmsServiceBroker@").println(Integer.toHexString(System.identityHashCode(ul2Var.a)));
        }
        SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss.SSS", Locale.US);
        if (this.c > 0) {
            PrintWriter printWriterAppend = printWriter.append((CharSequence) str).append("lastConnectedTime=");
            long j = this.c;
            String str2 = simpleDateFormat.format(new Date(j));
            StringBuilder sb = new StringBuilder(String.valueOf(j).length() + 1 + String.valueOf(str2).length());
            sb.append(j);
            sb.append(" ");
            sb.append(str2);
            printWriterAppend.println(sb.toString());
        }
        if (this.b > r9) {
            printWriter.append((CharSequence) str).append("lastSuspendedCause=");
            int i = this.a;
            if (i == 1) {
                printWriter.append("CAUSE_SERVICE_DISCONNECTED");
            } else if (i == 2) {
                printWriter.append("CAUSE_NETWORK_LOST");
            } else if (i != 3) {
                printWriter.append((CharSequence) String.valueOf(i));
            } else {
                printWriter.append("CAUSE_DEAD_OBJECT_EXCEPTION");
            }
            PrintWriter printWriterAppend2 = printWriter.append(" lastSuspendedTime=");
            long j2 = this.b;
            String str3 = simpleDateFormat.format(new Date(j2));
            StringBuilder sb2 = new StringBuilder(String.valueOf(j2).length() + 1 + String.valueOf(str3).length());
            sb2.append(j2);
            sb2.append(" ");
            sb2.append(str3);
            printWriterAppend2.println(sb2.toString());
        }
        if (this.e > 0) {
            printWriter.append((CharSequence) str).append("lastFailedStatus=").append((CharSequence) jp.a(this.d));
            PrintWriter printWriterAppend3 = printWriter.append(" lastFailedTime=");
            long j3 = this.e;
            String str4 = simpleDateFormat.format(new Date(j3));
            StringBuilder sb3 = new StringBuilder(String.valueOf(j3).length() + 1 + String.valueOf(str4).length());
            sb3.append(j3);
            sb3.append(" ");
            sb3.append(str4);
            printWriterAppend3.println(sb3.toString());
        }
    }

    public String e() {
        return "com.google.android.gms.signin.internal.ISignInService";
    }

    public String f() {
        return "com.google.android.gms.signin.service.START";
    }

    public boolean g() {
        return getMinApkVersion() >= 211700000;
    }

    public final Feature[] getAvailableFeatures() {
        df3 df3Var = this.z;
        if (df3Var == null) {
            return null;
        }
        return df3Var.b;
    }

    public final String getEndpointPackageName() {
        if (isConnected() && this.g != null) {
            return "com.google.android.gms";
        }
        t31.b("Failed to connect when checking package");
        return null;
    }

    public final String getLastDisconnectMessage() {
        return this.f;
    }

    public int getMinApkVersion() {
        return 12451000;
    }

    public final void getRemoteService(IAccountAccessor iAccountAccessor, Set set) {
        AttributionSource attributionSource;
        Bundle bundleC = c();
        String attributionTag = (Build.VERSION.SDK_INT < 31 || this.w == null || (attributionSource = (AttributionSource) this.w.b) == null || attributionSource.getAttributionTag() == null) ? this.v : attributionSource.getAttributionTag();
        String str = attributionTag;
        short s = this.t;
        int i = GoogleApiAvailabilityLight.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        Scope[] scopeArr = wf0.o;
        Bundle bundle = new Bundle();
        Feature[] featureArr = wf0.p;
        wf0 wf0Var = new wf0(6, s, i, null, null, scopeArr, bundle, null, featureArr, featureArr, true, 0, false, str);
        wf0Var.d = this.h.getPackageName();
        wf0Var.g = bundleC;
        if (set != null) {
            wf0Var.f = (Scope[]) set.toArray(new Scope[0]);
        }
        if (requiresSignIn()) {
            wf0Var.h = new Account("<<default account>>", "com.google");
            if (iAccountAccessor != null) {
                wf0Var.e = iAccountAccessor.asBinder();
            }
        }
        wf0Var.i = A;
        wf0Var.j = b();
        if (this instanceof e73) {
            wf0Var.m = true;
        }
        try {
            synchronized (this.l) {
                try {
                    ul2 ul2Var = this.m;
                    if (ul2Var != null) {
                        ul2Var.g1(new f43(this, this.zzd.get()), wf0Var);
                    } else {
                        Log.w("GmsClient", "mServiceBroker is null, client disconnected");
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        } catch (DeadObjectException e) {
            Log.w("GmsClient", "IGmsServiceBroker.getService failed", e);
            int i2 = this.zzd.get();
            lr2 lr2Var = this.j;
            lr2Var.sendMessage(lr2Var.obtainMessage(6, i2, 3));
        } catch (RemoteException e2) {
            e = e2;
            Log.w("GmsClient", "IGmsServiceBroker.getService failed", e);
            int i3 = this.zzd.get();
            fa3 fa3Var = new fa3(this, 8, null, null);
            lr2 lr2Var2 = this.j;
            lr2Var2.sendMessage(lr2Var2.obtainMessage(1, i3, -1, fa3Var));
        } catch (SecurityException e3) {
            throw e3;
        } catch (RuntimeException e4) {
            e = e4;
            Log.w("GmsClient", "IGmsServiceBroker.getService failed", e);
            int i4 = this.zzd.get();
            fa3 fa3Var2 = new fa3(this, 8, null, null);
            lr2 lr2Var3 = this.j;
            lr2Var3.sendMessage(lr2Var3.obtainMessage(1, i4, -1, fa3Var2));
        }
    }

    public final IBinder getServiceBrokerBinder() {
        synchronized (this.l) {
            try {
                ul2 ul2Var = this.m;
                if (ul2Var == null) {
                    return null;
                }
                return ul2Var.a;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final Intent getSignInIntent() {
        throw new UnsupportedOperationException("Not a sign in API");
    }

    public final void h(ConnectionResult connectionResult) {
        this.d = connectionResult.getErrorCode();
        this.e = System.currentTimeMillis();
    }

    public void i(int i) {
        this.a = i;
        this.b = System.currentTimeMillis();
    }

    public final boolean isConnected() {
        boolean z;
        synchronized (this.k) {
            z = this.q == 4;
        }
        return z;
    }

    public final boolean isConnecting() {
        boolean z;
        synchronized (this.k) {
            byte b = this.q;
            z = true;
            if (b != 2 && b != 3) {
                z = false;
            }
        }
        return z;
    }

    public final /* synthetic */ boolean j(int i, int i2, IInterface iInterface) {
        synchronized (this.k) {
            try {
                if (this.q != i) {
                    return false;
                }
                l(i2, iInterface);
                return true;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final /* synthetic */ void k() {
        byte b;
        int i;
        synchronized (this.k) {
            b = this.q;
        }
        if (b == 3) {
            this.y = true;
            i = 5;
        } else {
            i = 4;
        }
        lr2 lr2Var = this.j;
        lr2Var.sendMessage(lr2Var.obtainMessage(i, this.zzd.get(), 16));
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void l(int i, IInterface iInterface) {
        r23 r23Var;
        if ((i == 4) != (iInterface != null)) {
            p5.g();
            return;
        }
        synchronized (this.k) {
            try {
                this.q = i;
                this.n = iInterface;
                Bundle bundle = null;
                if (i == 1) {
                    k73 k73Var = this.p;
                    if (k73Var != null) {
                        mj3 mj3Var = this.i;
                        String str = (String) this.g.b;
                        e03.g(str);
                        this.g.getClass();
                        if (this.u == null) {
                            this.h.getClass();
                        }
                        mj3Var.c(str, k73Var, this.g.a);
                        this.p = null;
                    }
                } else if (i == 2 || i == 3) {
                    k73 k73Var2 = this.p;
                    if (k73Var2 != null && (r23Var = this.g) != null) {
                        String str2 = (String) r23Var.b;
                        StringBuilder sb = new StringBuilder(String.valueOf(str2).length() + 70 + "com.google.android.gms".length());
                        sb.append("Calling connect() while still connected, missing disconnect() for ");
                        sb.append(str2);
                        sb.append(" on com.google.android.gms");
                        Log.e("GmsClient", sb.toString());
                        mj3 mj3Var2 = this.i;
                        String str3 = (String) this.g.b;
                        e03.g(str3);
                        this.g.getClass();
                        if (this.u == null) {
                            this.h.getClass();
                        }
                        mj3Var2.c(str3, k73Var2, this.g.a);
                        this.zzd.incrementAndGet();
                    }
                    k73 k73Var3 = new k73(this, this.zzd.get());
                    this.p = k73Var3;
                    String strF = f();
                    boolean zG = g();
                    r23 r23Var2 = new r23();
                    r23Var2.b = strF;
                    r23Var2.a = zG;
                    this.g = r23Var2;
                    if (zG && getMinApkVersion() < 17895000) {
                        throw new IllegalStateException("Internal Error, the minimum apk version of this BaseGmsClient is too low to support dynamic lookup. Start service action: ".concat(String.valueOf((String) this.g.b)));
                    }
                    mj3 mj3Var3 = this.i;
                    String str4 = (String) this.g.b;
                    e03.g(str4);
                    this.g.getClass();
                    String name = this.u;
                    if (name == null) {
                        name = this.h.getClass().getName();
                    }
                    ConnectionResult connectionResultB = mj3Var3.b(new xh3(str4, this.g.a), k73Var3, name, vg0.C);
                    if (!connectionResultB.isSuccess()) {
                        String str5 = (String) this.g.b;
                        StringBuilder sb2 = new StringBuilder(String.valueOf(str5).length() + 34 + "com.google.android.gms".length());
                        sb2.append("unable to connect to service: ");
                        sb2.append(str5);
                        sb2.append(" on com.google.android.gms");
                        Log.w("GmsClient", sb2.toString());
                        int errorCode = connectionResultB.getErrorCode() == -1 ? 16 : connectionResultB.getErrorCode();
                        if (connectionResultB.getResolution() != null) {
                            bundle = new Bundle();
                            bundle.putParcelable(KEY_PENDING_INTENT, connectionResultB.getResolution());
                        }
                        int i2 = this.zzd.get();
                        wb3 wb3Var = new wb3(this, errorCode, bundle);
                        lr2 lr2Var = this.j;
                        lr2Var.sendMessage(lr2Var.obtainMessage(7, i2, -1, wb3Var));
                    }
                } else if (i == 4) {
                    e03.g(iInterface);
                    this.c = System.currentTimeMillis();
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void onUserSignOut(me meVar) {
        k11 k11Var = (k11) meVar;
        k11Var.getClass();
        ((zabk) k11Var.b).m.n.post(new mj2(k11Var));
    }

    public final boolean providesSignIn() {
        return false;
    }

    public final boolean requiresAccount() {
        return false;
    }

    public final boolean requiresGooglePlayServices() {
        return true;
    }

    public boolean requiresSignIn() {
        return false;
    }

    public final void disconnect(String str) {
        this.f = str;
        disconnect();
    }
}
