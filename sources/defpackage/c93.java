package defpackage;

import java.io.File;
import java.io.FilenameFilter;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class c93 implements FilenameFilter {
    public static final /* synthetic */ c93 zza = new c93();

    @Override // java.io.FilenameFilter
    public final boolean accept(File file, String str) {
        return f93.a.matcher(str).matches();
    }
}
