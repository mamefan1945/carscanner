package defpackage;

import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.util.ArrayList;
import java.util.Map;
import java.util.TreeMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wu2 extends z13 {
    public final TreeMap a = new TreeMap();

    public wu2(File file, File file2) throws IOException {
        ArrayList arrayListA = f93.a(file, file2);
        int i = 0;
        if (arrayListA.isEmpty()) {
            throw new t13(String.format("Virtualized slice archive empty for %s, %s", file, file2));
        }
        int size = arrayListA.size();
        long length = 0;
        while (i < size) {
            Object obj = arrayListA.get(i);
            i++;
            File file3 = (File) obj;
            this.a.put(Long.valueOf(length), file3);
            length += file3.length();
        }
    }

    public final long a() {
        Map.Entry entryLastEntry = this.a.lastEntry();
        return ((File) entryLastEntry.getValue()).length() + ((Long) entryLastEntry.getKey()).longValue();
    }

    public final FileInputStream c(long j, Long l) {
        FileInputStream fileInputStream = new FileInputStream((File) this.a.get(l));
        if (fileInputStream.skip(j - l.longValue()) == j - l.longValue()) {
            return fileInputStream;
        }
        throw new t13("Virtualized slice archive corrupt, could not skip in file with key " + l);
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
    }
}
