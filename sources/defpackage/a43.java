package defpackage;

import com.google.android.gms.tasks.Continuation;
import com.google.android.gms.tasks.OnCanceledListener;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a43 implements kj3, OnSuccessListener, OnFailureListener, OnCanceledListener {
    public final /* synthetic */ byte a;
    public final Executor b;
    public final Continuation c;
    public final rm3 d;

    public /* synthetic */ a43(Executor executor, Continuation continuation, rm3 rm3Var, byte b) {
        this.a = b;
        this.b = executor;
        this.c = continuation;
        this.d = rm3Var;
    }

    @Override // defpackage.kj3
    public final void a(Task task) {
        switch (this.a) {
            case 0:
                this.b.execute(new w23(this, task, (byte) 20, false));
                break;
            default:
                this.b.execute(new w23(this, task, (byte) 21, false));
                break;
        }
    }

    @Override // com.google.android.gms.tasks.OnCanceledListener
    public void onCanceled() {
        this.d.c();
    }

    @Override // com.google.android.gms.tasks.OnFailureListener
    public void onFailure(Exception exc) {
        this.d.b(exc);
    }

    @Override // com.google.android.gms.tasks.OnSuccessListener
    public void onSuccess(Object obj) {
        this.d.a(obj);
    }

    @Override // defpackage.kj3
    public final void zzb() {
        switch (this.a) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }
}
