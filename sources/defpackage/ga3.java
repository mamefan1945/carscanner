package defpackage;

import com.google.android.play.core.tasks.OnFailureListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class ga3 implements OnFailureListener {
    public static final /* synthetic */ ga3 zza = new ga3();

    @Override // com.google.android.play.core.tasks.OnFailureListener
    public final void onFailure(Exception exc) {
        ng3.e.e(String.format("Could not sync active asset packs. %s", exc), new Object[0]);
    }
}
