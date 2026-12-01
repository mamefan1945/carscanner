package defpackage;

import android.os.RemoteException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ik2 implements ok2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ pn2 b;

    public ik2(pn2 pn2Var, byte b) {
        this.a = b;
        switch (b) {
            case 1:
                Objects.requireNonNull(pn2Var);
                this.b = pn2Var;
                break;
            default:
                Objects.requireNonNull(pn2Var);
                this.b = pn2Var;
                break;
        }
    }

    @Override // defpackage.ok2
    public final int a() {
        switch (this.a) {
            case 0:
                return 4;
            default:
                return 5;
        }
    }

    @Override // defpackage.ok2
    public final void b() {
        byte b = this.a;
        pn2 pn2Var = this.b;
        switch (b) {
            case 0:
                ao aoVar = pn2Var.a;
                aoVar.getClass();
                try {
                    ug3 ug3Var = (ug3) aoVar.c;
                    ug3Var.l1(ug3Var.i1(), 12);
                } catch (RemoteException e) {
                    ui2.g(e);
                    return;
                }
                break;
            default:
                ao aoVar2 = pn2Var.a;
                aoVar2.getClass();
                try {
                    ug3 ug3Var2 = (ug3) aoVar2.c;
                    ug3Var2.l1(ug3Var2.i1(), 3);
                } catch (RemoteException e2) {
                    ui2.g(e2);
                }
                break;
        }
    }
}
