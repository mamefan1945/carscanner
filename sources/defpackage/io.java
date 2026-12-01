package defpackage;

import android.graphics.Typeface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class io {
    public final /* synthetic */ byte a;
    public final /* synthetic */ jo b;

    public /* synthetic */ io(jo joVar, byte b) {
        this.a = b;
        this.b = joVar;
    }

    public final void a(Typeface typeface) {
        byte b = this.a;
        jo joVar = this.b;
        switch (b) {
            case 0:
                if (joVar.m(typeface)) {
                    joVar.i(false);
                }
                break;
            default:
                if (joVar.o(typeface)) {
                    joVar.i(false);
                }
                break;
        }
    }
}
