package defpackage;

import android.view.View;
import androidx.appcompat.widget.l;
import androidx.core.view.ViewPropertyAnimatorListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u32 extends aj2 {
    public final /* synthetic */ byte c;
    public boolean d;
    public int e;
    public final /* synthetic */ Object f;

    public u32(fd2 fd2Var) {
        this.c = (byte) 1;
        this.f = fd2Var;
        this.d = false;
        this.e = 0;
    }

    @Override // defpackage.aj2, androidx.core.view.ViewPropertyAnimatorListener
    public void onAnimationCancel(View view) {
        switch (this.c) {
            case 0:
                this.d = true;
                break;
        }
    }

    @Override // androidx.core.view.ViewPropertyAnimatorListener
    public final void onAnimationEnd(View view) {
        byte b = this.c;
        Object obj = this.f;
        switch (b) {
            case 0:
                if (!this.d) {
                    ((l) obj).a.setVisibility(this.e);
                }
                break;
            default:
                int i = this.e + 1;
                this.e = i;
                fd2 fd2Var = (fd2) obj;
                if (i == fd2Var.a.size()) {
                    ViewPropertyAnimatorListener viewPropertyAnimatorListener = fd2Var.d;
                    if (viewPropertyAnimatorListener != null) {
                        viewPropertyAnimatorListener.onAnimationEnd(null);
                    }
                    this.e = 0;
                    this.d = false;
                    fd2Var.e = false;
                }
                break;
        }
    }

    @Override // defpackage.aj2, androidx.core.view.ViewPropertyAnimatorListener
    public final void onAnimationStart(View view) {
        byte b = this.c;
        Object obj = this.f;
        switch (b) {
            case 0:
                ((l) obj).a.setVisibility(0);
                break;
            default:
                if (!this.d) {
                    this.d = true;
                    ViewPropertyAnimatorListener viewPropertyAnimatorListener = ((fd2) obj).d;
                    if (viewPropertyAnimatorListener != null) {
                        viewPropertyAnimatorListener.onAnimationStart(null);
                    }
                    break;
                }
                break;
        }
    }

    public u32(l lVar, int i) {
        this.c = (byte) 0;
        this.f = lVar;
        this.e = i;
        this.d = false;
    }
}
