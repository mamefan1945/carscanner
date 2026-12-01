package defpackage;

import android.os.Bundle;
import android.os.ParcelFileDescriptor;
import com.google.android.play.core.tasks.zzi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class so2 extends ko2 {
    public final /* synthetic */ byte c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ so2(kq2 kq2Var, zzi zziVar, byte b) {
        super(kq2Var, zziVar);
        this.c = b;
    }

    @Override // defpackage.ko2
    public void h1(Bundle bundle, Bundle bundle2) {
        switch (this.c) {
            case 1:
                super.h1(bundle, bundle2);
                this.a.zze((ParcelFileDescriptor) bundle.getParcelable("chunk_file_descriptor"));
                break;
            default:
                super.h1(bundle, bundle2);
                break;
        }
    }
}
