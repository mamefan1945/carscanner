package defpackage;

import android.os.Parcel;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p43 extends jj2 implements dk3 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ TaskCompletionSource c;
    public final /* synthetic */ Object d;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public p43(Boolean bool, TaskCompletionSource taskCompletionSource) {
        this();
        this.b = (byte) 1;
        this.d = bool;
        this.c = taskCompletionSource;
    }

    @Override // defpackage.dk3
    public final void X(rg3 rg3Var) {
        byte b = this.b;
        TaskCompletionSource taskCompletionSource = this.c;
        switch (b) {
            case 0:
                px2.s(rg3Var.a, null, taskCompletionSource);
                break;
            case 1:
                px2.s(rg3Var.a, this.d, taskCompletionSource);
                break;
            default:
                px2.s(rg3Var.a, null, taskCompletionSource);
                break;
        }
    }

    @Override // defpackage.dk3
    public final void a() {
        byte b = this.b;
        Object obj = this.d;
        switch (b) {
            case 0:
                ((n63) obj).d();
                break;
            case 1:
                break;
            default:
                ((a73) obj).a();
                break;
        }
    }

    @Override // defpackage.jj2
    public final boolean i1(Parcel parcel, int i) {
        if (i != 1) {
            if (i != 2) {
                return false;
            }
            a();
            return true;
        }
        rg3 rg3Var = (rg3) pz2.a(parcel, rg3.CREATOR);
        pz2.c(parcel);
        X(rg3Var);
        return true;
    }

    public p43() {
        super("com.google.android.gms.location.internal.IFusedLocationProviderCallback", (byte) 3);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ p43(TaskCompletionSource taskCompletionSource, jj2 jj2Var, byte b) {
        this();
        this.b = b;
        this.c = taskCompletionSource;
        this.d = jj2Var;
    }

    private final void k1() {
    }
}
