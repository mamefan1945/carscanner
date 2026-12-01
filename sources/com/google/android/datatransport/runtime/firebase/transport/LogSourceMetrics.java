package com.google.android.datatransport.runtime.firebase.transport;

import com.google.firebase.encoders.annotations.Encodable;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LogSourceMetrics {
    public static final LogSourceMetrics c = new Builder().build();
    public final String a;
    public final List b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public String a = "";
        public List b = new ArrayList();

        public Builder addLogEventDropped(LogEventDropped logEventDropped) {
            this.b.add(logEventDropped);
            return this;
        }

        public LogSourceMetrics build() {
            return new LogSourceMetrics(this.a, Collections.unmodifiableList(this.b));
        }

        public Builder setLogEventDroppedList(List<LogEventDropped> list) {
            this.b = list;
            return this;
        }

        public Builder setLogSource(String str) {
            this.a = str;
            return this;
        }
    }

    public LogSourceMetrics(String str, List list) {
        this.a = str;
        this.b = list;
    }

    public static LogSourceMetrics getDefaultInstance() {
        return c;
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    @Encodable.Field
    public List<LogEventDropped> getLogEventDroppedList() {
        return this.b;
    }

    public String getLogSource() {
        return this.a;
    }
}
