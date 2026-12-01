package defpackage;

import android.os.SystemClock;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.internal.ApiKey;
import com.google.android.gms.common.api.internal.GoogleApiManager;
import com.google.android.gms.common.api.internal.zabk;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.Task;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rj2 implements OnCompleteListener {
    public final GoogleApiManager a;
    public final int b;
    public final ApiKey c;
    public final long d;
    public final long e;

    public rj2(GoogleApiManager googleApiManager, int i, ApiKey apiKey, long j, long j2) {
        this.a = googleApiManager;
        this.b = i;
        this.c = apiKey;
        this.d = j;
        this.e = j2;
    }

    /* JADX WARN: Code duplicated, block: B:26:0x0031 A[RETURN] */
    public static ar a(zabk zabkVar, ne neVar, int i) {
        df3 df3Var = neVar.z;
        ar arVar = df3Var == null ? null : df3Var.d;
        if (arVar != null && arVar.b) {
            int[] iArr = arVar.d;
            int i2 = 0;
            if (iArr == null) {
                int[] iArr2 = arVar.f;
                if (iArr2 != null) {
                    while (i2 < iArr2.length) {
                        if (iArr2[i2] != i) {
                            i2++;
                        }
                    }
                    if (zabkVar.l < arVar.e) {
                        return arVar;
                    }
                } else if (zabkVar.l < arVar.e) {
                    return arVar;
                }
            } else {
                while (i2 < iArr.length) {
                    if (iArr[i2] != i) {
                        i2++;
                    } else if (zabkVar.l < arVar.e) {
                        return arVar;
                    }
                }
            }
        }
        return null;
    }

    @Override // com.google.android.gms.tasks.OnCompleteListener
    public final void onComplete(Task task) {
        int i;
        int i2;
        int i3;
        int statusCode;
        int i4;
        long j;
        long j2;
        GoogleApiManager googleApiManager = this.a;
        if (googleApiManager.d()) {
            sm1 sm1Var = rm1.a().a;
            if (sm1Var == null || sm1Var.b) {
                zabk zabkVar = (zabk) googleApiManager.j.get(this.c);
                if (zabkVar == null || !(zabkVar.zaf() instanceof ne)) {
                    return;
                }
                ne neVar = (ne) zabkVar.zaf();
                long j3 = this.d;
                int errorCode = 0;
                boolean z = j3 > 0;
                short s = neVar.t;
                if (sm1Var != null) {
                    z &= sm1Var.c;
                    i = sm1Var.d;
                    i3 = sm1Var.e;
                    i2 = sm1Var.a;
                    if (neVar.z != null && !neVar.isConnecting()) {
                        ar arVarA = a(zabkVar, neVar, this.b);
                        if (arVarA == null) {
                            return;
                        }
                        boolean z2 = arVarA.c && j3 > 0;
                        i3 = arVarA.e;
                        z = z2;
                    }
                } else {
                    i = 5000;
                    i2 = 0;
                    i3 = 100;
                }
                int i5 = i;
                int iElapsedRealtime = -1;
                if (task.isSuccessful()) {
                    i4 = 0;
                } else if (task.isCanceled()) {
                    errorCode = -1;
                    i4 = 100;
                } else {
                    Exception exception = task.getException();
                    if (exception instanceof r7) {
                        Status statusA = ((r7) exception).a();
                        statusCode = statusA.getStatusCode();
                        ConnectionResult connectionResult = statusA.getConnectionResult();
                        if (connectionResult != null) {
                            i4 = statusCode;
                            errorCode = connectionResult.getErrorCode();
                        }
                    } else {
                        statusCode = 101;
                    }
                    i4 = statusCode;
                    errorCode = -1;
                }
                if (z) {
                    long j4 = this.e;
                    long jCurrentTimeMillis = System.currentTimeMillis();
                    iElapsedRealtime = (int) (SystemClock.elapsedRealtime() - j4);
                    j2 = jCurrentTimeMillis;
                    j = j3;
                } else {
                    j = 0;
                    j2 = 0;
                }
                sj2 sj2Var = new sj2(new q01(this.b, i4, errorCode, j, j2, null, null, s, iElapsedRealtime), i2, i5, i3);
                yk2 yk2Var = googleApiManager.n;
                yk2Var.sendMessage(yk2Var.obtainMessage(18, sj2Var));
            }
        }
    }
}
