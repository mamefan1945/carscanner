package defpackage;

import androidx.emoji2.text.flatbuffer.Table;
import java.nio.ByteBuffer;
import java.util.Comparator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z02 implements Comparator {
    public final /* synthetic */ ByteBuffer a;
    public final /* synthetic */ Table b;

    public z02(Table table, ByteBuffer byteBuffer) {
        this.b = table;
        this.a = byteBuffer;
    }

    @Override // java.util.Comparator
    public final int compare(Object obj, Object obj2) {
        return this.b.keysCompare((Integer) obj, (Integer) obj2, this.a);
    }
}
